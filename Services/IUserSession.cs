using MyMvvmApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyMvvmApp.Services
{
    public interface IUserSession
    {
        AuthResponseDto? CurrentUser { get; }
        bool IsAuthenticated { get; }
        event Action? AuthStateChanged;

        void SetUser(UserDto? user, string? accessToken, string? refreshToken);
        void Clear();
    }
}
