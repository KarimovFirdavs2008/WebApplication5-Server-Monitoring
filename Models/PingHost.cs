using System.ComponentModel.DataAnnotations;

namespace WebApplication5.Models;

public class PingHost
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = "";

    [Required]
    [MaxLength(255)]
    public string HostAddress { get; set; } = "";

    public bool IsActive { get; set; }

    public bool IsEnabled { get; set; } = true;
    
    public string? LastStatus { get; set; }

    public long? LastResponseTimeMs { get; set; }

    public DateTime? LastCheckedAt { get; set; }

    public ICollection<PingHistory> History { get; set; }
        = new List<PingHistory>();
    
}