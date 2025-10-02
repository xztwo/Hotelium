using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using HotelServer.Accom.Data;
using HotelServer.Accom.Models;
using HotelServer.Accommodation;
using Microsoft.EntityFrameworkCore;
using HotelServer.Cmn;
using ProtoClient = HotelServer.Accommodation.Client;
using ProtoBooking = HotelServer.Booking;
using Service = HotelServer.Accommodation.Service; // Добавлено для устранения неоднозначности

namespace HotelServer.Accom.Services
{
    public class AccommodationServiceImpl : AccommodationService.AccommodationServiceBase
    {
        private readonly AccommodationDbContext _context;
        private readonly ProtoBooking.BookingService.BookingServiceClient _bookingClient;

        public AccommodationServiceImpl(AccommodationDbContext context, ProtoBooking.BookingService.BookingServiceClient bookingClient)
        {
            _context = context;
            _bookingClient = bookingClient;
        }

        public override async Task<AccommodationResponse> CreateAccommodation(CreateAccommodationRequest request, ServerCallContext context)
        {
            // Рассчитываем количество ночей
            var nights = (request.PlannedCheckOutDate.ToDateTime() - request.CheckInDate.ToDateTime()).Days;

            var accommodation = new Models.Accommodations
            {
                BookingId = request.BookingId > 0 ? request.BookingId : null,
                RoomId = request.RoomId,
                CheckInDate = request.CheckInDate.ToDateTime(),
                PlannedCheckOutDate = request.PlannedCheckOutDate?.ToDateTime(),
                BasePrice = (decimal)request.BasePrice,
                TotalCost = (decimal)request.BasePrice * nights, // Только стоимость проживания
                Status = "Active",
                PaidAmount = 0
            };

            _context.Accommodations.Add(accommodation);
            await _context.SaveChangesAsync();

            if (request.MainClientId > 0)
            {
                _context.AccommodationClients.Add(new AccommodationClient
                {
                    AccommodationId = accommodation.Id,
                    ClientId = request.MainClientId,
                    IsMainGuest = true,
                    AddedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
            }

            return new AccommodationResponse
            {
                Accommodation = MapToGrpcModel(accommodation)
            };
        }

        public override async Task<DeleteResponse> DeleteAccommodation(DeleteAccommodationRequest request, ServerCallContext context)
        {
            try
            {
                // Находим проживание с клиентами и услугами
                var accommodation = await _context.Accommodations
                    .Include(a => a.Clients)
                    .Include(a => a.Services)
                    .FirstOrDefaultAsync(a => a.Id == request.AccommodationId);

                if (accommodation == null)
                {
                    return new DeleteResponse
                    {
                        Success = false,
                        Message = "Проживание не найдено"
                    };
                }

                // Проверяем статус (нельзя удалить завершенные проживания)
                if (accommodation.Status == "Closed" || accommodation.Status == "CheckedOut")
                {
                    return new DeleteResponse
                    {
                        Success = false,
                        Message = "Нельзя удалить завершенное проживание"
                    };
                }

                // Удаляем связанные записи (клиентов и услуги)
                _context.AccommodationClients.RemoveRange(accommodation.Clients);
                _context.AccommodationServiceRecords.RemoveRange(accommodation.Services);

                // Удаляем само проживание
                _context.Accommodations.Remove(accommodation);
                await _context.SaveChangesAsync();

                return new DeleteResponse
                {
                    Success = true,
                    Message = "Проживание успешно удалено"
                };
            }
            catch (Exception ex)
            {
                // Логирование ошибки (если есть логгер)
                Console.WriteLine($"Ошибка при удалении проживания: {ex.Message}");

                return new DeleteResponse
                {
                    Success = false,
                    Message = "Произошла ошибка при удалении проживания"
                };
            }
        }


        public override async Task<ServiceResponse> AddServiceWithPayment(AddServiceWithPaymentRequest request, ServerCallContext context)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var serviceCatalog = await _context.ServiceCatalogs.FindAsync(request.ServiceId);
                if (serviceCatalog == null)
                    throw new RpcException(new Status(StatusCode.NotFound, "Service not found"));

                // Получаем проживание со всеми услугами (кроме новой, которую мы добавляем)
                var accommodation = await _context.Accommodations
                    .Include(a => a.Services)
                    .FirstOrDefaultAsync(a => a.Id == request.AccommodationId);

                if (accommodation == null)
                    throw new RpcException(new Status(StatusCode.NotFound, "Accommodation not found"));

                // Рассчитываем стоимость новой услуги
                decimal serviceCost = serviceCatalog.Price * request.Quantity;

                // Создаем запись об услуге
                var record = new Models.AccommodationServiceRecord
                {
                    AccommodationId = request.AccommodationId,
                    ServiceId = request.ServiceId,
                    Quantity = request.Quantity,
                    Timestamp = DateTime.UtcNow,
                    TotalPrice = serviceCost,
                    IsPaid = request.PayNow,
                    PaymentDate = request.PayNow ? DateTime.UtcNow : null,
                    PaymentMethod = request.PaymentMethod,
                    Notes = "Added via AddServiceWithPayment"
                };

                // Рассчитываем новую общую стоимость:
                // 1. Стоимость проживания (BasePrice * количество ночей)
                int nights = (accommodation.PlannedCheckOutDate - accommodation.CheckInDate)?.Days ?? 0;
                decimal stayCost = accommodation.BasePrice * nights;

                // 2. Сумма старых услуг (без новой)
                decimal existingServicesCost = accommodation.Services.Sum(s => s.TotalPrice);

                // 3. Общая стоимость = проживание + старые услуги + новая услуга
                accommodation.TotalCost = stayCost + existingServicesCost + serviceCost;

                // Если оплата сейчас - добавляем в PaidAmount
                if (request.PayNow)
                {
                    accommodation.PaidAmount += serviceCost;
                }

                // Добавляем запись об услуге после расчета стоимости
                _context.AccommodationServiceRecords.Add(record);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new ServiceResponse
                {
                    Service = ConvertToGrpcServiceRecord(record, serviceCatalog)
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"Error in AddServiceWithPayment: {ex.Message}");
                throw new RpcException(new Status(StatusCode.Internal, "Failed to add service"));
            }
        }

        // Новый метод преобразования (аналог MapToGrpcServiceRecord)
        private Accommodation.AccommodationServiceRecord ConvertToGrpcServiceRecord(
        Models.AccommodationServiceRecord record,
        ServiceCatalog service)
        {
            var grpcRecord = new Accommodation.AccommodationServiceRecord
            {
                Id = record.Id,
                AccommodationId = record.AccommodationId,
                Service = new Service
                {
                    Id = service.Id,
                    Name = service.Name,
                    Description = service.Description,
                    Price = (double)service.Price
                },
                Quantity = record.Quantity,
                Timestamp = Timestamp.FromDateTime(record.Timestamp),
                TotalPrice = (double)record.TotalPrice,
                IsPaid = record.IsPaid,
                PaymentMethod = record.PaymentMethod ?? string.Empty
            };

            // Обработка nullable PaymentDate
            if (record.PaymentDate.HasValue)
            {
                grpcRecord.PaymentDate = Timestamp.FromDateTime(record.PaymentDate.Value);
            }

            return grpcRecord;
        }

        public override async Task<ClientResponse> AddClient(AddClientRequest request, ServerCallContext context)
        {
            var client = new AccommodationClient
            {
                AccommodationId = request.AccommodationId,
                ClientId = request.ClientId,
                IsMainGuest = request.IsMainGuest,
                AddedAt = DateTime.UtcNow
            };

            _context.AccommodationClients.Add(client);
            await _context.SaveChangesAsync();

            return new ClientResponse
            {
                Client = new ProtoClient
                {
                    Id = client.Id,
                    AccommodationId = client.AccommodationId,
                    ClientId = client.ClientId,
                    IsMainGuest = client.IsMainGuest,
                    AddedAt = Timestamp.FromDateTime(client.AddedAt)
                }
            };
        }

        public override async Task<ServiceResponse> AddService(AddServiceRequest request, ServerCallContext context)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var serviceCatalog = await _context.ServiceCatalogs.FindAsync(request.ServiceId);
                if (serviceCatalog == null)
                    throw new RpcException(new Status(StatusCode.NotFound, "Service not found"));

                // Получаем проживание со всеми услугами
                var accommodation = await _context.Accommodations
                    .Include(a => a.Services)
                    .FirstOrDefaultAsync(a => a.Id == request.AccommodationId);

                if (accommodation == null)
                    throw new RpcException(new Status(StatusCode.NotFound, "Accommodation not found"));

                // Рассчитываем стоимость новой услуги
                decimal serviceCost = serviceCatalog.Price * request.Quantity;

                // Создаем запись об услуге (без оплаты)
                var service = new Models.AccommodationServiceRecord
                {
                    AccommodationId = request.AccommodationId,
                    ServiceId = request.ServiceId,
                    Quantity = request.Quantity,
                    Timestamp = DateTime.UtcNow,
                    TotalPrice = serviceCost,
                    IsPaid = false,
                    PaymentMethod = "not_paid",
                    Notes = "Added via AddService"
                };

                _context.AccommodationServiceRecords.Add(service);

                // Рассчитываем новую общую стоимость:
                // 1. Стоимость проживания
                int nights = (accommodation.PlannedCheckOutDate - accommodation.CheckInDate)?.Days ?? 0;
                decimal stayCost = accommodation.BasePrice * nights;

                // 2. Сумма ВСЕХ услуг
                decimal allServicesCost = accommodation.Services.Sum(s => s.TotalPrice) + serviceCost;

                // 3. Общая стоимость
                accommodation.TotalCost = stayCost + allServicesCost;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new ServiceResponse
                {
                    Service = new Accommodation.AccommodationServiceRecord
                    {
                        Id = service.Id,
                        AccommodationId = service.AccommodationId,
                        Service = new Service
                        {
                            Id = serviceCatalog.Id,
                            Name = serviceCatalog.Name,
                            Description = serviceCatalog.Description,
                            Price = (double)serviceCatalog.Price
                        },
                        Quantity = service.Quantity,
                        Timestamp = Timestamp.FromDateTime(service.Timestamp),
                        TotalPrice = (double)service.TotalPrice,
                        IsPaid = false
                    }
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"Error in AddService: {ex.Message}");
                throw new RpcException(new Status(StatusCode.Internal, "Failed to add service"));
            }
        }

        public override async Task<AccommodationResponse> GetAccommodation(GetAccommodationRequest request, ServerCallContext context)
        {
            var accommodation = await _context.Accommodations
                .Include(a => a.Clients)
                .Include(a => a.Services)
                .ThenInclude(s => s.Service)
                .FirstOrDefaultAsync(a => a.Id == request.AccommodationId);

            if (accommodation == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, "Accommodation not found"));
            }

            // Получаем данные бронирования через gRPC, если BookingId есть
            ProtoBooking.Booking? booking = null;
            if (accommodation.BookingId.HasValue)
            {
                try
                {
                    var bookingReply = await _bookingClient.GetBookingAsync(new ProtoBooking.GetBookingRequest
                    {
                        Id = accommodation.BookingId.Value
                    });
                    booking = bookingReply.Booking;
                }
                catch (RpcException)
                {
                    // Можно залогировать ошибку или проигнорировать, если бронирование не найдено
                }
            }

            return new AccommodationResponse
            {
                Accommodation = MapToGrpcModel(accommodation, booking)
            };
        }

        public override async Task<PaymentResponse> AddPayment(AddPaymentRequest request, ServerCallContext context)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var accommodation = await _context.Accommodations.FindAsync(request.AccommodationId);
                if (accommodation == null)
                {
                    throw new RpcException(new Status(StatusCode.NotFound, "Accommodation not found"));
                }

                accommodation.PaidAmount += (decimal)request.Amount;

                // Проверяем, не превышает ли оплата общую стоимость
                if (accommodation.PaidAmount > accommodation.TotalCost)
                {
                    throw new RpcException(new Status(StatusCode.InvalidArgument,
                        "Payment amount exceeds total cost"));
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new PaymentResponse
                {
                    Success = true,
                    Message = "Payment added",
                    NewBalance = (double)accommodation.PaidAmount
                };
            }
            catch (RpcException)
            {
                await transaction.RollbackAsync();
                throw;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"Error in AddPayment: {ex.Message}");
                throw new RpcException(new Status(StatusCode.Internal, "Failed to add payment"));
            }
        }

        public override async Task<CheckOutResponse> CheckOut(CheckOutRequest request, ServerCallContext context)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var accommodation = await _context.Accommodations
                    .Include(a => a.Services)
                    .ThenInclude(s => s.Service)
                    .FirstOrDefaultAsync(a => a.Id == request.AccommodationId);

                if (accommodation == null)
                {
                    throw new RpcException(new Status(StatusCode.NotFound, "Accommodation not found"));
                }

                // Рассчитываем оставшуюся сумму к оплате
                var remainingBalance = accommodation.TotalCost - accommodation.PaidAmount;

                // Если есть неоплаченные услуги - помечаем их как оплаченные "на номер"
                foreach (var service in accommodation.Services.Where(s => !s.IsPaid))
                {
                    service.IsPaid = true;
                    service.PaymentDate = DateTime.UtcNow;
                    service.PaymentMethod = "room_charge";
                }

                accommodation.ActualCheckOutDate = DateTime.UtcNow;
                accommodation.Status = "Closed";
                accommodation.PaidAmount = accommodation.TotalCost; // Полная оплата при выселении

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                var invoice = new Invoice
                {
                    AccommodationId = accommodation.Id,
                    TotalAmount = (double)accommodation.TotalCost,
                    PaidAmount = (double)accommodation.PaidAmount,
                    RemainingBalance = (double)remainingBalance
                };

                foreach (var service in accommodation.Services)
                {
                    invoice.Items.Add(new InvoiceItem
                    {
                        Description = service.Service.Name,
                        Quantity = service.Quantity,
                        UnitPrice = (double)service.Service.Price,
                        TotalPrice = (double)service.TotalPrice
                    });
                }

                return new CheckOutResponse
                {
                    Success = true,
                    Message = "Accommodation closed",
                    Invoice = invoice
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"Error in CheckOut: {ex.Message}");
                throw new RpcException(new Status(StatusCode.Internal, "Failed to check out"));
            }
        }

        public override async Task<ServicesResponse> GetAllServices(Cmn.Empty request, ServerCallContext context)
        {
            try
            {
                // Получаем все услуги из базы данных
                var services = await _context.ServiceCatalogs
                    .AsNoTracking()
                    .ToListAsync();

                var response = new ServicesResponse();

                // Преобразуем в gRPC-формат
                foreach (var service in services)
                {
                    response.Services.Add(new Service
                    {
                        Id = service.Id,
                        Name = service.Name,
                        Description = service.Description ?? string.Empty,
                        Price = (double)service.Price
                    });
                }

                return response;
            }
            catch (Exception ex)
            {
                // Логируем ошибку
                Console.WriteLine($"Error getting services: {ex.Message}");
                throw new RpcException(new Status(StatusCode.Internal, "Failed to retrieve services"));
            }
        }

        public override async Task<AccommodationsResponse> GetAllAccommodations(Cmn.Empty request, ServerCallContext context)
        {
            var accommodations = await _context.Accommodations
                .Include(a => a.Clients)
                .Include(a => a.Services)
                .ThenInclude(s => s.Service)
                .ToListAsync();

            var response = new AccommodationsResponse();
            response.Accommodations.AddRange(accommodations.Select(a => MapToGrpcModel(a)));
            return response;
        }

        private Accommodation.Accommodation MapToGrpcModel(Accommodations accommodation, ProtoBooking.Booking? booking = null)
        {
            var grpcModel = new Accommodation.Accommodation
            {
                Id = accommodation.Id,
                BookingId = accommodation.BookingId ?? 0,
                RoomNumber = accommodation.RoomId,
                CheckInDate = Timestamp.FromDateTime(accommodation.CheckInDate),
                BasePrice = (double)accommodation.BasePrice,
                TotalCost = (double)accommodation.TotalCost,
                PaidAmount = (double)accommodation.PaidAmount,
                Status = accommodation.Status,
                RoomCost = (double)(accommodation.BasePrice *
                  ((accommodation.PlannedCheckOutDate - accommodation.CheckInDate)?.Days ?? 0))

            };

            if (accommodation.PlannedCheckOutDate.HasValue)
            {
                grpcModel.PlannedCheckOutDate = Timestamp.FromDateTime(accommodation.PlannedCheckOutDate.Value);
            }

            if (accommodation.ActualCheckOutDate.HasValue)
            {
                grpcModel.ActualCheckOutDate = Timestamp.FromDateTime(accommodation.ActualCheckOutDate.Value);
            }

            // Здесь при необходимости можно добавить поля из booking, например:
            // if (booking != null) { grpcModel.SomeField = booking.SomeField; }

            foreach (var client in accommodation.Clients)
            {
                grpcModel.Clients.Add(new ProtoClient
                {
                    Id = client.Id,
                    AccommodationId = client.AccommodationId,
                    ClientId = client.ClientId,
                    IsMainGuest = client.IsMainGuest,
                    AddedAt = Timestamp.FromDateTime(client.AddedAt)
                });
            }

            foreach (var service in accommodation.Services)
            {
                grpcModel.Services.Add(new Accommodation.AccommodationServiceRecord
                {
                    Id = service.Id,
                    AccommodationId = service.AccommodationId,
                    Service = new Service
                    {
                        Id = service.Service.Id,
                        Name = service.Service.Name,
                        Description = service.Service.Description,
                        Price = (double)service.Service.Price
                    },
                    Quantity = service.Quantity,
                    Timestamp = Timestamp.FromDateTime(service.Timestamp),
                    TotalPrice = (double)service.TotalPrice
                });
            }

            return grpcModel;
        }
    }
}
