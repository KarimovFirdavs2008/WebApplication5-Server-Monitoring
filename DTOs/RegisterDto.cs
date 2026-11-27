using System.ComponentModel.DataAnnotations;

namespace WebApplication5.DTOs;

public class RegisterDto
{
    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = "";

    [Required]
    [MinLength(2)]
    public string Password { get; set; } = "";
}