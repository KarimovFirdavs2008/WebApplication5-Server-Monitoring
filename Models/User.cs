using System.ComponentModel.DataAnnotations;

namespace WebApplication5.Models;

public class User
{
    public int Id { get; set; }
    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = "";
    [Required]
    [MaxLength(255)]
    public string PasswordHash { get; set; } = "";
    [Required]
    [MaxLength(50)]
    public string Role { get; set; } = "";
    public bool IsActive { get; set; } = true;
}