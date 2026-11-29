using System;
using System.Collections.Generic;
using System.Text;

namespace MyMvvmApp.Models
{
    public class AuthResponseDto
    {
        public UserDto? User { get; set; }
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
    }
    public class UserDto
    {
        public string? Id { get; set; }
        public string? Email { get; set; }
        public string? Name { get; set; }
        public string Avatar { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
