using System;
using System.Collections.Generic;
using System.Text;

namespace AsesoriasCore.DTOs
{
    public class LoginResponseDTO
    {
        public string Jwt { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
    }

    public class RefreshRequestDTO
    {
        public string? RefreshToken { get; set; }
    }
}
