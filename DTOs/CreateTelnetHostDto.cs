using System.ComponentModel.DataAnnotations;

namespace WebApplication5.DTOs;

public class CreateTelnetHostDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = "";

    [Required]
    [MaxLength(255)]
    public string HostAddress { get; set; } = "";

    [Range(1, 65535)]
    public int Port { get; set; }
}