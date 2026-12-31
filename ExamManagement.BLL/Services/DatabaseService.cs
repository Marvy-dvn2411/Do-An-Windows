using ExamManagement.BLL.Interfaces;
using ExamManagement.DAL.Context;
using ExamManagement.DAL.Seed;
using ExamManagement.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ExamManagement.BLL.Services;

public class DatabaseService : IDatabaseService
{
    private readonly IDbContextFactory<ExamDbContext> _contextFactory;

    public DatabaseService(IDbContextFactory<ExamDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<OperationResult> TestConnectionAsync(string connectionString, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return OperationResult.Fail("Chuỗi kết nối không được để trống.");
        }

        try
        {
            var options = new DbContextOptionsBuilder<ExamDbContext>()
                .UseSqlServer(connectionString, sql => sql.CommandTimeout(8))
                .Options;

            await using var context = new ExamDbContext(options);
            if (await context.Database.CanConnectAsync(ct))
            {
                return OperationResult.Ok("Kết nối thành công tới cơ sở dữ liệu SQL Server!");
            }

            // Nếu CSDL đích chưa tồn tại, kiểm tra kết nối tới master bằng EF Core
            var config = ParseConnectionString(connectionString);
            config.Database = "master";
            var masterOptions = new DbContextOptionsBuilder<ExamDbContext>()
                .UseSqlServer(config.BuildConnectionString(), sql => sql.CommandTimeout(8))
                .Options;

            await using var masterContext = new ExamDbContext(masterOptions);
            if (await masterContext.Database.CanConnectAsync(ct))
            {
                return OperationResult.Ok("Kết nối SQL Server thành công! Cơ sở dữ liệu sẽ tự động được tạo và nạp dữ liệu mẫu khi đăng nhập.");
            }

            return OperationResult.Fail("Không thể kết nối tới SQL Server. Vui lòng kiểm tra tên Server, dịch vụ SQL Server hoặc tài khoản xác thực.");
        }
        catch (Exception ex)
        {
            return OperationResult.Fail($"Lỗi kết nối SQL Server: {ex.Message}");
        }
    }

    public async Task<OperationResult> InitializeAndSeedAsync(CancellationToken ct = default)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync(ct);
            await DbInitializer.InitializeAsync(context, useEnsureCreatedFallback: false, ct);
            return OperationResult.Ok("Khởi tạo CSDL và dữ liệu mẫu thành công.");
        }
        catch (Exception ex)
        {
            return OperationResult.Fail($"Không thể khởi tạo CSDL: {ex.Message}");
        }
    }

    public DatabaseConfigDto ParseConnectionString(string connectionString)
    {
        var dto = new DatabaseConfigDto();
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return dto;
        }

        var pairs = connectionString.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var pair in pairs)
        {
            var idx = pair.IndexOf('=');
            if (idx <= 0) continue;

            var key = pair[..idx].Trim().ToLowerInvariant();
            var value = pair[(idx + 1)..].Trim();

            switch (key)
            {
                case "server":
                case "data source":
                    dto.Server = value;
                    break;
                case "database":
                case "initial catalog":
                    dto.Database = value;
                    break;
                case "trusted_connection":
                case "integrated security":
                    dto.IntegratedSecurity = value.Equals("true", StringComparison.OrdinalIgnoreCase)
                                             || value.Equals("sspi", StringComparison.OrdinalIgnoreCase);
                    break;
                case "user id":
                case "uid":
                    dto.Username = value;
                    dto.IntegratedSecurity = false;
                    break;
                case "password":
                case "pwd":
                    dto.Password = value;
                    break;
                case "trustservercertificate":
                    dto.TrustServerCertificate = value.Equals("true", StringComparison.OrdinalIgnoreCase);
                    break;
            }
        }

        return dto;
    }
}
