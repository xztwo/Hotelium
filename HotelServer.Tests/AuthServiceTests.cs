using Xunit;
using Moq;
using HotelServer.Auth.Services;
using HotelServer.Auth.Data;
using HotelServer.Auth.Models;
using Microsoft.EntityFrameworkCore;
using Grpc.Core;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using HotelServer.Auth;
using HotelServer.Cmn;

namespace HotelServer.Tests
{
    public class AuthServiceTests
    {
        private AuthServiceImpl GetServiceWithDb(List<Users> users = null)
        {
            var options = new DbContextOptionsBuilder<AuthDbContext>()
                .UseInMemoryDatabase(databaseName: "AuthTestDb" + System.Guid.NewGuid())
                .Options;
            var db = new AuthDbContext(options);
            if (users != null)
            {
                db.Users.AddRange(users);
                db.SaveChanges();
            }
            return new AuthServiceImpl(db);
        }

        [Fact]
        public async Task Login_Success()
        {
            var password = "1234";
            var hash = BCrypt.Net.BCrypt.HashPassword(password);
            var service = GetServiceWithDb(new List<Users> { new Users { Username = "user", PasswordHash = hash, Role = "admin" } });
            var req = new LoginRequest { Username = "user", Password = password };
            var resp = await service.Login(req, null);
            Assert.True(resp.Success);
            Assert.Equal("admin", resp.Role);
        }

        [Fact]
        public async Task Login_Fail_WrongPassword()
        {
            var hash = BCrypt.Net.BCrypt.HashPassword("1234");
            var service = GetServiceWithDb(new List<Users> { new Users { Username = "user", PasswordHash = hash, Role = "admin" } });
            var req = new LoginRequest { Username = "user", Password = "wrong" };
            var resp = await service.Login(req, null);
            Assert.False(resp.Success);
        }

        [Fact]
        public async Task CreateUser_Success()
        {
            var service = GetServiceWithDb();
            var req = new CreateUserRequest { Username = "newuser", Password = "pass", Role = "user" };
            var resp = await service.CreateUser(req, null);
            Assert.Equal("newuser", resp.Username);
            Assert.Equal("user", resp.Role);
        }

        [Fact]
        public async Task CreateUser_AlreadyExists_Throws()
        {
            var service = GetServiceWithDb(new List<Users> { new Users { Username = "user", PasswordHash = "hash", Role = "admin" } });
            var req = new CreateUserRequest { Username = "user", Password = "pass", Role = "user" };
            await Assert.ThrowsAsync<RpcException>(() => service.CreateUser(req, null));
        }

        [Fact]
        public async Task ResetPassword_UserNotFound_Throws()
        {
            var service = GetServiceWithDb();
            var req = new ResetPasswordRequest { UserId = 1 };
            await Assert.ThrowsAsync<RpcException>(() => service.ResetPassword(req, null));
        }

        [Fact]
        public async Task DeleteUser_Success()
        {
            var service = GetServiceWithDb(new List<Users> { new Users { Id = 1, Username = "user", PasswordHash = "hash", Role = "admin" } });
            var req = new DeleteUserRequest { Id = 1 };
            var resp = await service.DeleteUser(req, null);
            Assert.True(resp.Success);
        }
    }
} 