using System.ComponentModel.DataAnnotations;

namespace WebApplication5.DTOs;

public class CreatePingHostDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = "";

    [Required]
    [MaxLength(255)]
    public string HostAddress { get; set; } = "";
}