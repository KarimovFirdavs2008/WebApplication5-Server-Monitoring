namespace WebApplication5.DTOs;

public class TelnetCheckResultDto
{
    public bool IsActive { get; set; }

    public string Status { get; set; } = "";

    public long ResponseTimeMs { get; set; }
}