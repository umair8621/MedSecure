using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.DTOs.Auth
{
    public class LoginRequestDto
    {
        [Required(ErrorMessage = "Username Is Requierd")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is requierd")]
        [MinLength(2, ErrorMessage = "Password must be at least 3 Digits")]
        public string Password { get; set; } = string.Empty;
    }
}
