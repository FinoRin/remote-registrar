using System.Collections.Concurrent;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
//using Microsoft.AspNetCore.Http.Results;

// Объявляем record В КОНЦЕ ФАЙЛА (после всего кода)
// Это правильно для верхнего уровня кода в .NET
//record DeviceInfo(string DeviceId, string Name, string PublicIp, int Port, DateTime LastSeen);

var builder = WebApplication.CreateBuilder(args);

// Добавляем CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors("AllowAll");

// Хранилище устройств
var devices = new ConcurrentDictionary<string, DeviceInfo>();



// Регистрация устройства
app.MapPost("/api/devices/register", (DeviceInfo device) =>
{
    device = device with { LastSeen = DateTime.UtcNow };
    devices[device.DeviceId] = device;
    return Microsoft.AspNetCore.Http.Results.Ok(new { message = "Registered", timestamp = DateTime.UtcNow });
});

// Получить список активных устройств
app.MapGet("/api/devices/list", () =>
{
    var active = devices.Values
        .Where(d => (DateTime.UtcNow - d.LastSeen).TotalMinutes < 5)
        .ToList();
    return Microsoft.AspNetCore.Http.Results.Ok(active);
});

// Проверка работоспособности
app.MapGet("/api/health", () => Microsoft.AspNetCore.Http.Results.Ok(new
{
    status = "ok",
    message = "Server is running!",
    timestamp = DateTime.UtcNow
}));



app.Run();

// Модель устройства (должна быть ВНЕ метода Main)
record DeviceInfo(string DeviceId, string Name, string PublicIp, int Port, DateTime LastSeen);