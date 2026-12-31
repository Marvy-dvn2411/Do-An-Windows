using ExamManagement.BLL.Interfaces;
using ExamManagement.BLL.Services;
using ExamManagement.DAL;
using Microsoft.Extensions.DependencyInjection;

namespace ExamManagement.BLL;

public static class DependencyInjection
{
    public static IServiceCollection AddExamManagementServices(this IServiceCollection services, string connectionString)
    {
        // Đăng ký tầng DAL thông qua BLL để GUI không bao giờ phải tham chiếu trực tiếp DAL hay EF Core
        services.AddDataAccessLayer(connectionString);

        services.AddTransient<IDatabaseService, DatabaseService>();
        services.AddTransient<IAuthService, AuthService>();
        services.AddTransient<IUserService, UserService>();
        services.AddTransient<ICatalogService, CatalogService>();
        services.AddTransient<IQuestionService, QuestionService>();
        services.AddTransient<IExamPaperService, ExamPaperService>();
        services.AddTransient<IExamSchedulingService, ExamSchedulingService>();
        services.AddTransient<IGradingService, GradingService>();
        services.AddTransient<IStatisticsService, StatisticsService>();
        services.AddTransient<IExportService, ExportService>();

        return services;
    }
}
