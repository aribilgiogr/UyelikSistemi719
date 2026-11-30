using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Concretes.DTOs.Auth
{
    public record LoginDto
    {
        [Required(ErrorMessage = "Kullanıcı adı zorunludur!")]
        [Display(Name = "Kullanıcı Adınız", Prompt = "Kullanıcı Adınız")]
        public string UserName { get; init; } = null!;

        [Required(ErrorMessage = "Parola zorunludur!")]
        [Display(Name = "Parolanız", Prompt = "Parolanız")]
        [DataType(DataType.Password)]
        public string Password { get; init; } = null!;

        [Display(Name = "Beni Hatırla")]
        public bool RememberMe { get; set; }
    }
}
