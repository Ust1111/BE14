using System.ComponentModel.DataAnnotations;

namespace CoinBackend.Models;

public class RegisterRequest
{
    [Required(ErrorMessage = "Имя пользователя обязательно")]
    [MinLength(3, ErrorMessage = "Имя пользователя должно быть не менее 3 символов")]
    [MaxLength(50, ErrorMessage = "Имя пользователя не более 50 символов")]
    public string Username { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Email обязателен")]
    [EmailAddress(ErrorMessage = "Неверный формат email")]
    public string Email { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Пароль обязателен")]
    [MinLength(6, ErrorMessage = "Пароль должен быть не менее 6 символов")]
    [MaxLength(100, ErrorMessage = "Пароль не более 100 символов")]
    public string Password { get; set; } = string.Empty;
}