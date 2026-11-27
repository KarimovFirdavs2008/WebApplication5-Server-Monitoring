using System.ComponentModel.DataAnnotations;

namespace WebApplication5.DTOs;

public class UpdateUserDto
{
    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = "";
    

    [MinLength(2)]
    public string? Password { get; set; }
}