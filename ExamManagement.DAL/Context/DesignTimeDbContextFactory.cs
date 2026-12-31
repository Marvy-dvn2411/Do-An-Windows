using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ExamManagement.DAL.Context;

/// <summary>
/// Hỗ trợ EF Core CLI (dotnet ef migrations add / database update) chạy trực tiếp trên project DAL
/// mà không cần project GUI phải tham chiếu EF Core hay DAL.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ExamDbContext>
{
    public ExamDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ExamDbContext>();
        var connectionString = Environment.GetEnvironmentVariable("EXAM_DB_CONNECTION")
            ?? @"Server=.\SQLEXPRESS;Database=ExamManagementDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";

        optionsBuilder.UseSqlServer(connectionString);
        return new ExamDbContext(optionsBuilder.Options);
    }
}
