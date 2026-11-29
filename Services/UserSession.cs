using MyMvvmApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyMvvmApp.Services
{
    public class UserSession : IUserSession
    {
        public AuthResponseDto? CurrentUser { get; private set; }
        public bool IsAuthenticated => CurrentUser != null;
        public event Action? AuthStateChanged;

        public void SetUser(UserDto? user, string? accessToken, string? refreshToken)
        {
            CurrentUser = new AuthResponseDto()
            {
                User = user,
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
            AuthStateChanged?.Invoke();
        }

        public void Clear()
        {
            CurrentUser = null;

            AuthStateChanged?.Invoke();
        }
    }
}