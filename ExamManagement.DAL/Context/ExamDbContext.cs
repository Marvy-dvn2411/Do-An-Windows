using ExamManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExamManagement.DAL.Context;

public class ExamDbContext : DbContext
{
    public ExamDbContext(DbContextOptions<ExamDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<StudentClass> StudentClasses => Set<StudentClass>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Lecturer> Lecturers => Set<Lecturer>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Chapter> Chapters => Set<Chapter>();
    public DbSet<ExamRoom> ExamRooms => Set<ExamRoom>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<ExamPaper> ExamPapers => Set<ExamPaper>();
    public DbSet<ExamPaperQuestion> ExamPaperQuestions => Set<ExamPaperQuestion>();
    public DbSet<ExamPeriod> ExamPeriods => Set<ExamPeriod>();
    public DbSet<ExamSession> ExamSessions => Set<ExamSession>();
    public DbSet<ExamRegistration> ExamRegistrations => Set<ExamRegistration>();
    public DbSet<ScoreAuditLog> ScoreAuditLogs => Set<ScoreAuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ExamDbContext).Assembly);
    }
}
