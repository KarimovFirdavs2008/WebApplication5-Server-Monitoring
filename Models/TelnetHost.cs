using System.ComponentModel.DataAnnotations;

namespace WebApplication5.Models;

public class TelnetHost
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = "";

    [Required]
    [MaxLength(255)]
    public string HostAddress { get; set; } = "";

    [Range(1, 65535)]
    public int Port { get; set; }

    public bool IsActive { get; set; }

    // Включено ли автоматическое обновление
    public bool IsEnabled { get; set; } = true;

    public string? LastStatus { get; set; }

    public long? LastResponseTimeMs { get; set; }

    public DateTime? LastCheckedAt { get; set; }
}