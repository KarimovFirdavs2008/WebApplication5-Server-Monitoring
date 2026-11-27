using System.Net.NetworkInformation;
using WebApplication5.Models;
using WebApplication5.Repositories;

namespace WebApplication5.Services;

public class PingService : IPingService
{
    private readonly IPingRepository _repository;
    private readonly ITelegramService _telegramService;

    public PingService(
        IPingRepository repository,
        ITelegramService telegramService)
    {
        _repository = repository;
        _telegramService = telegramService;
    }

    public Task<List<PingHost>> GetAllAsync()
    {
        return _repository.GetAllAsync();
    }

    public Task<PingHost?> GetByIdAsync(int id)
    {
        return _repository.GetByIdAsync(id);
    }

    public async Task AddAsync(string name, string hostAddress)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Введите имя сервера.");

        if (string.IsNullOrWhiteSpace(hostAddress))
            throw new ArgumentException("Введите адрес хоста.");

        if (hostAddress.Contains('/') ||
            hostAddress.Contains('\\') ||
            hostAddress.Contains('@') ||
            hostAddress.Contains(' '))
        {
            throw new ArgumentException("Некорректный адрес хоста.");
        }

        var host = new PingHost
        {
            Name = name.Trim(),
            HostAddress = hostAddress.Trim(),
            IsActive = false,
            LastStatus = "Ожидание"
        };

        await _repository.AddAsync(host);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var host = await _repository.GetByIdAsync(id);

        if (host == null)
            return false;

        // Сохраняем данные перед удалением
        string name = host.Name;
        string address = host.HostAddress;

        // Удаляем хост из базы данных
        await _repository.DeleteAsync(host);

        // Отправляем уведомление в Telegram
        string message =
            $"🗑 Ping-хост удалён\n" +
            $"Имя: {name}\n" +
            $"Адрес: {address}\n" +
            $"Время: {DateTime.Now}";

        await _telegramService.SendMessageAsync(message);

        return true;
    }

    public async Task<bool> CheckHostAsync(int id)
    {
        var host = await _repository.GetByIdAsync(id);

        if (host == null || !host.IsEnabled)
            return false;

        bool isFirstCheck = host.LastCheckedAt == null;

        await CheckOneAsync(host);
        await _repository.SaveChangesAsync();

        if (isFirstCheck)
        {
            string message =
                $"🔔 Первый результат проверки Ping\n" +
                $"Имя: {host.Name}\n" +
                $"Адрес: {host.HostAddress}\n" +
                $"Статус: {(host.IsActive ? "🟢 Активен" : "🔴 Неактивен")}\n" +
                $"Время: {DateTime.Now}";

            await _telegramService.SendMessageAsync(message);
        }

        return true;
    }

    public async Task CheckAllAsync(CancellationToken cancellationToken)
    {
        var hosts = await _repository.GetAllAsync();

        var notifications = new List<string>();

        foreach (var host in hosts)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!host.IsEnabled)
                continue;

            bool isFirstCheck = host.LastCheckedAt == null;

            await CheckOneAsync(host);

            if (isFirstCheck)
            {
                string message =
                    $"🔔 Первый результат проверки Ping\n" +
                    $"Имя: {host.Name}\n" +
                    $"Адрес: {host.HostAddress}\n" +
                    $"Статус: {(host.IsActive ? "🟢 Активен" : "🔴 Неактивен")}\n" +
                    $"Время: {DateTime.Now}";

                notifications.Add(message);
            }
        }

        await _repository.SaveChangesAsync();

        foreach (var message in notifications)
        {
            await _telegramService.SendMessageAsync(message);
        }
    }

    private static async Task CheckOneAsync(PingHost host)
    {
        string status;
        long? responseTime = null;
        bool isActive = false;

        try
        {
            using var ping = new Ping();

            var reply = await ping.SendPingAsync(
                host.HostAddress,
                3000
            );

            status = reply.Status.ToString();

            isActive = reply.Status == IPStatus.Success;

            if (isActive)
                responseTime = reply.RoundtripTime;
        }
        catch (Exception ex) when (
            ex is PingException ||
            ex is System.Net.Sockets.SocketException ||
            ex is ArgumentException)
        {
            status = "Error";
        }

        host.IsActive = isActive;
        host.LastStatus = status;
        host.LastResponseTimeMs = responseTime;
        host.LastCheckedAt = DateTime.UtcNow;

        host.History.Add(new PingHistory
        {
            Status = status,
            ResponseTimeMs = responseTime,
            CheckedAt = DateTime.UtcNow
        });
    }
   
    public async Task<bool> SetEnabledAsync(int id, bool isEnabled)
    {
        var host = await _repository.GetByIdAsync(id);

        if (host == null)
            return false;

        // Если состояние не изменилось, ничего не делаем
        if (host.IsEnabled == isEnabled)
            return true;

        host.IsEnabled = isEnabled;

        if (isEnabled)
        {
            // Сразу проверяем хост после включения
            await CheckOneAsync(host);

            // Сохраняем результат проверки в базе
            await _repository.SaveChangesAsync();

            string status = host.IsActive
                ? "🟢 Доступен"
                : "🔴 Недоступен";

            string responseTime = host.LastResponseTimeMs.HasValue
                ? $"{host.LastResponseTimeMs} мс"
                : "Нет ответа";

            string message =
                $"✅ Ping-хост включён и проверен\n" +
                $"Имя: {host.Name}\n" +
                $"Адрес: {host.HostAddress}\n" +
                $"Результат: {status}\n" +
                $"Статус: {host.LastStatus}\n" +
                $"Время ответа: {responseTime}\n" +
                $"Время проверки: {DateTime.Now}";

            await _telegramService.SendMessageAsync(message);
        }
        else
        {
            // Сохраняем отключение
            await _repository.SaveChangesAsync();

            string message =
                $"⚠️ Ping-хост отключён\n" +
                $"Имя: {host.Name}\n" +
                $"Адрес: {host.HostAddress}\n" +
                $"Время: {DateTime.Now}";

            await _telegramService.SendMessageAsync(message);
        }

        return true;
    }

}