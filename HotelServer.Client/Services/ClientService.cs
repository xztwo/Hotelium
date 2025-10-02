using Grpc.Core;
using HotelServer.Client.Data;
using HotelServer.Client.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using HotelServer.Cmn;

namespace HotelServer.Client.Services
{
    public class ClientServiceImpl : ClientService.ClientServiceBase
    {
        private readonly ClientDbContext _db;
        private readonly ILogger<ClientServiceImpl> _logger;

        public ClientServiceImpl(ClientDbContext db, ILogger<ClientServiceImpl> logger)
        {
            _db = db;
            _logger = logger;
        }

        public override async Task<ClientListResponse> GetAllClients(Empty request, ServerCallContext context)
        {
            try
            {
                // Добавьте логгирование для диагностики
                _logger.LogInformation("Запрос GetAllClients получен");

                if (!await _db.Database.CanConnectAsync())
                {
                    _logger.LogError("Нет подключения к БД");
                    throw new RpcException(new Status(StatusCode.Internal, "Database unavailable"));
                }

                var clients = await _db.Clients.AsNoTracking().ToListAsync();
                var response = new ClientListResponse();

                foreach (var client in clients)
                {
                    response.Clients.Add(new ClientResponse
                    {
                        Id = client.Id,
                        LastName = client.LastName,
                        FirstName = client.FirstName,
                        MiddleName = client.MiddleName ?? "",
                        Phone = client.Phone,
                        PassportSeries = client.PassportSeries,
                        PassportNumber = client.PassportNumber,
                        Email = client.Email ?? "",
                        Success = true
                    });
                }

                _logger.LogInformation($"Возвращено {response.Clients.Count} клиентов");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка в GetAllClients");
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }
        public override async Task<ClientResponse> AddClient(ClientRequest request, ServerCallContext context)
        {
            try
            {
                var normalizedPhone = NormalizePhone(request.Phone);

                if (!IsValidPhone(normalizedPhone))
                    return new ClientResponse { Success = false, Message = "Неверный формат телефона. Используйте формат +7XXXXXXXXXX" };

                if (!IsValidPassport(request.PassportSeries, request.PassportNumber))
                    return new ClientResponse { Success = false, Message = "Неверные паспортные данные. Серия - 4 цифры, номер - 6 цифр" };

                if (!string.IsNullOrEmpty(request.Email) && !IsValidEmail(request.Email))
                    return new ClientResponse { Success = false, Message = "Неверный формат email" };

                //if (await _db.Clients.AnyAsync(c =>
                //    c.PassportSeries == request.PassportSeries &&
                //    c.PassportNumber == request.PassportNumber))
                //{
                //    return new ClientResponse { Success = false, Message = "Клиент с такими паспортными данными уже существует" };
                //}

                var client = new Clients
                {
                    LastName = request.LastName.Trim(),
                    FirstName = request.FirstName.Trim(),
                    MiddleName = request.MiddleName?.Trim(),
                    Phone = normalizedPhone,
                    PassportSeries = request.PassportSeries?.Trim() ?? "",
                    PassportNumber = request.PassportNumber?.Trim() ?? "",
                    Email = request.Email?.Trim().ToLower(),
                    PasswordHash = string.IsNullOrWhiteSpace(request.PasswordHash)
                        ? null
                        : BCrypt.Net.BCrypt.HashPassword(request.PasswordHash)
                };

                await _db.Clients.AddAsync(client);
                await _db.SaveChangesAsync();

                return new ClientResponse
                {
                    Id = client.Id,
                    FullName = GetFullName(client),
                    Phone = FormatPhone(client.Phone),
                    Passport = $"{client.PassportSeries} {client.PassportNumber}",
                    Email = client.Email ?? "",
                    Success = true,
                    Message = "Клиент успешно добавлен"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка добавления клиента");
                return new ClientResponse { Success = false, Message = "Ошибка сервера" };
            }
        }

        public override async Task<ClientResponse> GetClient(GetClientRequest request, ServerCallContext context)
        {
            try
            {
                var client = await _db.Clients.FindAsync(request.Id);
                if (client == null)
                {
                    return new ClientResponse
                    {
                        Success = false,
                        Message = "Клиент не найден"
                    };
                }

                return new ClientResponse
                {
                    Id = client.Id,
                    LastName = client.LastName,
                    FirstName = client.FirstName,
                    MiddleName = client.MiddleName ?? "",
                    Phone = client.Phone,
                    PassportSeries = client.PassportSeries,
                    PassportNumber = client.PassportNumber,
                    Email = client.Email ?? "",
                    FullName = $"{client.LastName} {client.FirstName} {client.MiddleName}".Trim(),
                    Passport = $"{client.PassportSeries} {client.PassportNumber}",
                    Success = true,
                    Message = "Данные клиента получены"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Ошибка получения клиента (ID: {request.Id})");
                return new ClientResponse
                {
                    Success = false,
                    Message = "Ошибка сервера"
                };
            }
        }

        public override async Task<ClientResponse> UpdateClient(UpdateClientRequest request, ServerCallContext context)
        {
            try
            {
                var client = await _db.Clients.FindAsync(request.Id);
                if (client == null)
                    return new ClientResponse { Success = false, Message = "Клиент не найден" };

                // Обновляем данные
                client.LastName = request.Client.LastName;
                client.FirstName = request.Client.FirstName;
                client.MiddleName = request.Client.MiddleName;
                client.Phone = request.Client.Phone;
                client.PassportSeries = request.Client.PassportSeries;
                client.PassportNumber = request.Client.PassportNumber;
                client.Email = request.Client.Email;

                _db.Clients.Update(client);
                await _db.SaveChangesAsync();

                return new ClientResponse
                {
                    Id = client.Id,
                    LastName = client.LastName,
                    FirstName = client.FirstName,
                    MiddleName = client.MiddleName ?? "",
                    Phone = client.Phone,
                    PassportSeries = client.PassportSeries,
                    PassportNumber = client.PassportNumber,
                    Email = client.Email ?? "",
                    FullName = $"{client.LastName} {client.FirstName} {client.MiddleName}".Trim(),
                    Passport = $"{client.PassportSeries} {client.PassportNumber}",
                    Success = true,
                    Message = "Данные клиента успешно обновлены"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка обновления клиента");
                return new ClientResponse { Success = false, Message = "Ошибка сервера" };
            }
        }

        public override async Task<DeleteClientResponse> DeleteClient(GetClientRequest request, ServerCallContext context)
        {
            try
            {
                var client = await _db.Clients.FindAsync(request.Id);
                if (client == null)
                    return new DeleteClientResponse { Success = false, Message = "Клиент не найден" };

                _db.Clients.Remove(client);
                await _db.SaveChangesAsync();

                return new DeleteClientResponse
                {
                    Success = true,
                    Message = "Клиент успешно удален"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка удаления клиента");
                return new DeleteClientResponse { Success = false, Message = "Ошибка сервера" };
            }
        }

        public override async Task<LoginClientResponse> LoginClient(LoginClientRequest request, ServerCallContext context)
        {
            var email = request.Email.Trim().ToLower();
            var client = await _db.Clients.FirstOrDefaultAsync(c => c.Email == email);

            if (client == null)
            {
                return new LoginClientResponse
                {
                    Success = false,
                    Message = "Клиент с таким email не найден"
                };
            }

            if (!BCrypt.Net.BCrypt.Verify(request.Password, client.PasswordHash))
            {
                return new LoginClientResponse
                {
                    Success = false,
                    Message = "Неверный пароль"
                };
            }

            return new LoginClientResponse
            {
                Success = true,
                Message = "Успешный вход",
                Client = new ClientResponse
                {
                    Id = client.Id,
                    LastName = client.LastName,
                    FirstName = client.FirstName,
                    MiddleName = client.MiddleName ?? "",
                    Email = client.Email,
                    Phone = client.Phone,
                    PassportSeries = client.PassportSeries,
                    PassportNumber = client.PassportNumber,
                    FullName = $"{client.LastName} {client.FirstName} {client.MiddleName}".Trim(),
                    Passport = $"{client.PassportSeries} {client.PassportNumber}",
                    Success = true
                }
            };
        }

        // Вспомогательные методы
        private string NormalizePhone(string phone)
        {
            // Удаляем все нецифровые символы, кроме +
            return string.Concat(phone.Where(c => char.IsDigit(c) || c == '+'));
        }

        private string FormatPhone(string phone)
        {
            // Форматируем номер для отображения: +7(XXX)XXX-XX-XX
            if (phone.Length == 12 && phone.StartsWith("+7"))
            {
                return $"+7({phone.Substring(2, 3)}){phone.Substring(5, 3)}-{phone.Substring(8, 2)}-{phone.Substring(10, 2)}";
            }
            return phone;
        }

        private bool IsValidPhone(string phone)
        {
            // Проверяем, что номер соответствует формату +7XXXXXXXXXX (11 цифр)
            var regex = new Regex(@"^\+7\d{10}$");
            return regex.IsMatch(phone);
        }

        private bool IsValidPassport(string series, string number)
        {
            if (string.IsNullOrWhiteSpace(series) && string.IsNullOrWhiteSpace(number))
                return true; // Паспорт не указан — это ОК
            return series?.Length == 4 &&
                   number?.Length == 6 &&
                   series.All(char.IsDigit) &&
                   number.All(char.IsDigit);
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private string GetFullName(Clients client)
        {
            return string.Join(" ", new[]
            {
                client.LastName,
                client.FirstName,
                client.MiddleName
            }.Where(s => !string.IsNullOrWhiteSpace(s)));
        }
    }
}