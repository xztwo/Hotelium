using Grpc.Core;
using HotelServer.Auth; // Для gRPC-классов
using HotelServer.Auth.Models; // Для EF-моделей
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using Google.Protobuf.WellKnownTypes;
using HotelServer.Auth.Data;

namespace HotelServer.Auth.Services
{
    public class AuthServiceImpl : AuthService.AuthServiceBase
    {
        private readonly AuthDbContext _db;

        public AuthServiceImpl(AuthDbContext db)
        {
            _db = db;
        }

        // Аутентификация пользователя
        public override async Task<LoginResponse> Login(LoginRequest request, ServerCallContext context)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == request.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "Неверный логин или пароль"
                };
            }

            return new LoginResponse
            {
                Success = true,
                Message = $"Добро пожаловать, {user.Role}!",
                Role = user.Role
            };
        }

        // Получение всех пользователей
        public override async Task<UserList> GetAllUsers(Cmn.Empty request, ServerCallContext context)
        {
            var users = await _db.Users
                .Select(u => new User // Теперь нет конфликта имен
                {
                    Id = u.Id,
                    Username = u.Username,
                    Role = u.Role
                })
                .ToListAsync();

            var response = new UserList();
            response.Users.AddRange(users);
            return response;
        }

        // Создание пользователя
        public override async Task<User> CreateUser(CreateUserRequest request, ServerCallContext context)
        {
            if (await _db.Users.AnyAsync(u => u.Username == request.Username))
            {
                throw new RpcException(new Status(StatusCode.AlreadyExists,
                    "Пользователь с таким логином уже существует"));
            }

            var user = new Users // Используем новое имя модели
            {
                Username = request.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = request.Role
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return new User
            {
                Id = user.Id,
                Username = user.Username,
                Role = user.Role
            };
        }

        public override async Task<ResetPasswordResponse> ResetPassword(ResetPasswordRequest request, ServerCallContext context)
        {
            var user = await _db.Users.FindAsync(request.UserId);
            if (user == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, "Пользователь не найден"));
            }

            // Генерируем новый пароль (если не указан в запросе)
            string newPassword = string.IsNullOrEmpty(request.NewPassword)
                ? GenerateRandomPassword(10)
                : request.NewPassword;

            // Хешируем пароль перед сохранением
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            await _db.SaveChangesAsync();

            return new ResetPasswordResponse
            {
                Success = true,
                NewPassword = newPassword // Возвращаем незахешированный пароль для однократного показа
            };
        }

        private string GenerateRandomPassword(int length)
        {
            const string chars = "ABCDEFGHJKLMNOPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz0123456789";
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[Random.Shared.Next(s.Length)]).ToArray());
        }

        // Обновление пользователя
        public override async Task<User> UpdateUser(UpdateUserRequest request, ServerCallContext context)
        {
            var user = await _db.Users.FindAsync(request.Id);
            if (user == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, "Пользователь не найден"));
            }

            // Обновляем основные данные
            user.Username = request.Username;
            user.Role = request.Role;

            // Обновляем пароль, если он указан
            if (!string.IsNullOrEmpty(request.NewPassword))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            }

            await _db.SaveChangesAsync();

            return new User
            {
                Id = user.Id,
                Username = user.Username,
                Role = user.Role
            };
        }

        // Удаление пользователя
        public override async Task<DeleteResponse> DeleteUser(DeleteUserRequest request, ServerCallContext context)
        {
            var user = await _db.Users.FindAsync(request.Id);
            if (user == null)
            {
                return new DeleteResponse
                {
                    Success = false,
                    Message = "Пользователь не найден"
                };
            }

            _db.Users.Remove(user);
            await _db.SaveChangesAsync();

            return new DeleteResponse
            {
                Success = true,
                Message = "Пользователь удалён"
            };
        }
    }
}