using System.ComponentModel.DataAnnotations;

namespace Core.Concretes.DTOs.Auth
{
    public record RegisterDto
    {
        [Required(ErrorMessage = "İsim zorunludur!")]
        [Display(Name = "İsim", Prompt = "İsim")]
        public string FirstName { get; init; } = null!;

        [Required(ErrorMessage = "Soyisim zorunludur!")]
        [Display(Name = "Soyisim", Prompt = "Soyisim")]
        public string LastName { get; init; } = null!;

        [Required(ErrorMessage = "Kullanıcı adı zorunludur!")]
        [Display(Name = "Kullanıcı Adınız", Prompt = "Kullanıcı Adınız")]
        public string UserName { get; init; } = null!;

        [Required(ErrorMessage = "Eposta zorunludur!")]
        [Display(Name = "Eposta Adresiniz", Prompt = "ornek@ornek.com")]
        [EmailAddress]
        public string Email { get; init; } = null!;

        [Required(ErrorMessage = "Parola zorunludur!")]
        [Display(Name = "Parolanız", Prompt = "Parolanız")]
        [DataType(DataType.Password)]
        public string Password { get; init; } = null!;

        [Required(ErrorMessage = "Onay Parolası zorunludur!")]
        [Display(Name = "Parola Onayı", Prompt = "Parola Onayı")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; init; } = null!;
    }
}
