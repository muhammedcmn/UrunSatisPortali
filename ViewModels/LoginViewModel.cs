using System.ComponentModel.DataAnnotations;

namespace UrunSatisPortali.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Kullanıcı adı giriniz.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre giriniz.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}