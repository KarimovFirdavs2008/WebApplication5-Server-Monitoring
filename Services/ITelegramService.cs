namespace WebApplication5.Services;

public interface ITelegramService
{
    Task SendMessageAsync(string message);
}