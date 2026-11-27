using System.ComponentModel.DataAnnotations;

namespace WebApplication5.Models;

public class PingHistory
{
    public int Id { get; set; }

    public int PingHostId { get; set; }

    [MaxLength(50)]
    public string Status { get; set; } = "";

    public long? ResponseTimeMs { get; set; }

    public DateTime CheckedAt { get; set; }

    public PingHost? PingHost { get; set; }
}