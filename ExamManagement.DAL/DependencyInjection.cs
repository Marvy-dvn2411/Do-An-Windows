using ExamManagement.DAL.Context;
using ExamManagement.DAL.Interfaces;
using ExamManagement.DAL.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ExamManagement.DAL;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccessLayer(this IServiceCollection services, string connectionString)
    {
        services.AddDbContextFactory<ExamDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsAssembly(typeof(ExamDbContext).Assembly.FullName);
                sql.EnableRetryOnFailure(maxRetryCount: 3);
            }));

        services.AddTransient<ExamDbContext>(sp =>
            sp.GetRequiredService<IDbContextFactory<ExamDbContext>>().CreateDbContext());

        services.AddTransient<IUnitOfWork, UnitOfWork.UnitOfWork>();
        services.AddSingleton<IUnitOfWorkFactory, UnitOfWorkFactory>();

        return services;
    }
}
