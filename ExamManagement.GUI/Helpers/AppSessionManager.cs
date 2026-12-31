using System.Text.Json;
using ExamManagement.BLL;
using ExamManagement.Models.DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExamManagement.GUI.Helpers;

public sealed class AppSessionManager : IDisposable
{
    private ServiceProvider? _serviceProvider;

    public string AppSettingsPath { get; }
    public string ConnectionString { get; private set; } = string.Empty;
    public CurrentUserSession? CurrentUser { get; set; }

    public IServiceProvider Services => _serviceProvider
        ?? throw new InvalidOperationException("ServiceProvider chưa được khởi tạo.");

    public AppSessionManager()
    {
        AppSettingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        ReloadFromConfig();
    }

    public T GetService<T>() where T : notnull => Services.GetRequiredService<T>();

    public void ReloadFromConfig()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .Build();

        ConnectionString = config.GetConnectionString("DefaultConnection")
            ?? @"Server=.\SQLEXPRESS;Database=ExamManagementDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";

        RebuildServices(ConnectionString);
    }

    public void SaveAndApplyConnectionString(string newConnectionString)
    {
        var payload = new
        {
            ConnectionStrings = new
            {
                DefaultConnection = newConnectionString
            }
        };

        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(AppSettingsPath, json);

        // Đồng thời cập nhật appsettings.json ở thư mục source nếu đang chạy từ bin\Debug\net10.0-windows
        try
        {
            var projectRootConfig = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "appsettings.json"));
            if (File.Exists(projectRootConfig) && !string.Equals(projectRootConfig, AppSettingsPath, StringComparison.OrdinalIgnoreCase))
            {
                File.WriteAllText(projectRootConfig, json);
            }
        }
        catch
        {
            // Bỏ qua nếu không nằm trong thư mục dev
        }

        ConnectionString = newConnectionString;
        RebuildServices(newConnectionString);
    }

    private void RebuildServices(string connectionString)
    {
        _serviceProvider?.Dispose();
        var services = new ServiceCollection();
        services.AddExamManagementServices(connectionString);
        _serviceProvider = services.BuildServiceProvider();
    }

    public void Dispose()
    {
        _serviceProvider?.Dispose();
        _serviceProvider = null;
    }
}
