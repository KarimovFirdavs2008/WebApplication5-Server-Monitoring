using System.Net.Http.Json;

namespace WebApplication5.Services;

public class TelegramService : ITelegramService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<TelegramService> _logger;

    public TelegramService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<TelegramService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendMessageAsync(string message)
    {
        var token = _configuration["Telegram:BotToken"];
        var chatId = _configuration["Telegram:ChatId"];

        if (string.IsNullOrWhiteSpace(token) ||
            string.IsNullOrWhiteSpace(chatId))
        {
            _logger.LogWarning("Telegram не настроен.");
            return;
        }

        try
        {
            var url = $"https://api.telegram.org/bot{token}/sendMessage";

            var response = await _httpClient.PostAsJsonAsync(url, new
            {
                chat_id = chatId,
                text = message
            });

            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError(
                    "Ошибка Telegram API: {StatusCode}. Ответ: {Response}",
                    response.StatusCode,
                    responseText);

                return;
            }

            _logger.LogInformation(
                "Telegram уведомление успешно отправлено.");
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Ошибка отправки сообщения в Telegram.");
        }
    }
}