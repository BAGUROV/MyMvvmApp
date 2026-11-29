using MyMvvmApp.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MyMvvmApp.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> LoginAsync(string email, string password);
        Task<UserDto?> RegisterAsync(string email, string name, string password);
        //Task<AuthResponseDto?> GetCurrentUserAsync(string accessToken);
        Task LogoutAsync(string refreshToken);
    }
}
