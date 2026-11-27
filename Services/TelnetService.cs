
using System.Diagnostics;
using System.Net.Sockets;
using WebApplication5.DTOs;
using WebApplication5.Models;
using WebApplication5.Repositories;

namespace WebApplication5.Services;

public class TelnetService : ITelnetService
{
    private readonly ITelnetRepository _repository;
    private readonly ITelegramService _telegramService;

    private const int TimeoutSeconds = 3;

    public TelnetService(
        ITelnetRepository repository,
        ITelegramService telegramService)
    {
        _repository = repository;
        _telegramService = telegramService;
    }

    public async Task<List<TelnetHost>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<TelnetHost?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    // Добавление нового Telnet-сервера
    public async Task AddAsync(CreateTelnetHostDto dto)
    {
        var host = new TelnetHost
        {
            Name = dto.Name,
            HostAddress = dto.HostAddress,
            Port = dto.Port,
            IsActive = false,
            IsEnabled = true,
            LastStatus = "Не проверялся",
            LastResponseTimeMs = null,
            LastCheckedAt = null
        };

        await _repository.AddAsync(host);
    }

    // Проверка одного сервера
    public async Task<bool> CheckHostAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var host = await _repository.GetByIdAsync(id);

        if (host == null)
            return false;

        // Если автоматическое обновление отключено,
        // проверку не выполняем и старый статус сохраняем.
        if (!host.IsEnabled)
            return false;

        // Проверяем, была ли это первая проверка
        bool isFirstCheck = host.LastCheckedAt == null;

        var result = await CheckAsync(
            host.HostAddress,
            host.Port,
            cancellationToken);

        host.IsActive = result.IsActive;
        host.LastStatus = result.Status;
        host.LastResponseTimeMs = result.ResponseTimeMs;
        host.LastCheckedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(host);

        // Уведомление отправляется только после первой проверки
        if (isFirstCheck)
        {
            string message =
                $"🖥 Новый Telnet-сервер проверен\n\n" +
                $"Имя: {host.Name}\n" +
                $"Адрес: {host.HostAddress}:{host.Port}\n" +
                $"Статус: {result.Status}\n" +
                $"Время ответа: {result.ResponseTimeMs} мс";

            await _telegramService.SendMessageAsync(message);
        }

        return true;
    }

    // Проверка всех включённых серверов
    public async Task CheckAllAsync(
        CancellationToken cancellationToken = default)
    {
        var hosts = await _repository.GetAllAsync();

        foreach (var host in hosts)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!host.IsEnabled)
                continue;

            await CheckHostAsync(host.Id, cancellationToken);
        }
    }

    // Включение и отключение автоматического обновления
    
    public async Task<bool> SetEnabledAsync(
        int id,
        bool isEnabled)
    {
        var host = await _repository.GetByIdAsync(id);

        if (host == null)
            return false;

        if (host.IsEnabled == isEnabled)
            return true;

        host.IsEnabled = isEnabled;

        if (isEnabled)
        {
            // Сразу выполняем TCP-проверку
            var result = await CheckAsync(
                host.HostAddress,
                host.Port
            );

            // Обновляем результат проверки
            host.IsActive = result.IsActive;
            host.LastStatus = result.Status;
            host.LastResponseTimeMs = result.ResponseTimeMs;
            host.LastCheckedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(host);

            string status = result.IsActive
                ? "🟢 Доступен"
                : "🔴 Недоступен";

            string message =
                $"✅ Telnet-сервер включён и проверен\n\n" +
                $"Имя: {host.Name}\n" +
                $"Адрес: {host.HostAddress}:{host.Port}\n" +
                $"Результат: {status}\n" +
                $"Статус: {result.Status}\n" +
                $"Время ответа: {result.ResponseTimeMs} мс\n" +
                $"Время проверки: {DateTime.Now}";

            await _telegramService.SendMessageAsync(message);
        }
        else
        {
            await _repository.UpdateAsync(host);

            string message =
                $"⚠️ Telnet-сервер отключён\n\n" +
                $"Имя: {host.Name}\n" +
                $"Адрес: {host.HostAddress}:{host.Port}\n" +
                $"Автоматическое обновление отключено.\n" +
                $"Время: {DateTime.Now}";

            await _telegramService.SendMessageAsync(message);
        }

        return true;
    }


    // Удаление сервера
    public async Task<bool> DeleteAsync(int id)
    {
        var host = await _repository.GetByIdAsync(id);

        if (host == null)
            return false;

        string name = host.Name;
        string address = host.HostAddress;
        int port = host.Port;

        await _repository.DeleteAsync(host);

        await _telegramService.SendMessageAsync(
            $"🗑 Telnet-сервер удалён\n\n" +
            $"Имя: {name}\n" +
            $"Адрес: {address}:{port}");

        return true;
    }

    // Реальная TCP-проверка Telnet
    public async Task<TelnetCheckResultDto> CheckAsync(
        string hostAddress,
        int port,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            if (string.IsNullOrWhiteSpace(hostAddress))
                throw new ArgumentException("Укажите адрес сервера.");

            if (port < 1 || port > 65535)
                throw new ArgumentException("Некорректный порт.");

            using var client = new TcpClient();

            using var timeoutCts =
                CancellationTokenSource.CreateLinkedTokenSource(
                    cancellationToken);

            timeoutCts.CancelAfter(
                TimeSpan.FromSeconds(TimeoutSeconds));

            await client.ConnectAsync(
                hostAddress,
                port,
                timeoutCts.Token);

            stopwatch.Stop();

            return new TelnetCheckResultDto
            {
                IsActive = true,
                Status = "Активен",
                ResponseTimeMs = stopwatch.ElapsedMilliseconds
            };
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex) when (
            ex is SocketException ||
            ex is OperationCanceledException ||
            ex is ArgumentException)
        {
            stopwatch.Stop();

            return new TelnetCheckResultDto
            {
                IsActive = false,
                Status = "Неактивен",
                ResponseTimeMs = stopwatch.ElapsedMilliseconds
            };
        }
    }
}
