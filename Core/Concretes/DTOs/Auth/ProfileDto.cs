using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Concretes.DTOs.Auth
{
    public class ProfileDto
    {
        public string Id { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? FullName { get; set; }
        public string Role { get; set; } = null!;
    }
}
