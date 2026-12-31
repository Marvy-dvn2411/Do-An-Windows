using ExamManagement.DAL.Context;
using ExamManagement.DAL.Interfaces;
using ExamManagement.DAL.Repositories;
using ExamManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace ExamManagement.DAL.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly ExamDbContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(ExamDbContext context)
    {
        _context = context;
        Users = new UserRepository(_context);
        StudentClasses = new GenericRepository<StudentClass>(_context);
        Students = new StudentRepository(_context);
        Lecturers = new LecturerRepository(_context);
        Subjects = new SubjectRepository(_context);
        Chapters = new GenericRepository<Chapter>(_context);
        ExamRooms = new GenericRepository<ExamRoom>(_context);
        Questions = new QuestionRepository(_context);
        ExamPapers = new ExamPaperRepository(_context);
        ExamPaperQuestions = new GenericRepository<ExamPaperQuestion>(_context);
        ExamPeriods = new GenericRepository<ExamPeriod>(_context);
        ExamSessions = new ExamSessionRepository(_context);
        ExamRegistrations = new ExamRegistrationRepository(_context);
        ScoreAuditLogs = new ScoreAuditLogRepository(_context);
    }

    public IUserRepository Users { get; }
    public IGenericRepository<StudentClass> StudentClasses { get; }
    public IStudentRepository Students { get; }
    public ILecturerRepository Lecturers { get; }
    public ISubjectRepository Subjects { get; }
    public IGenericRepository<Chapter> Chapters { get; }
    public IGenericRepository<ExamRoom> ExamRooms { get; }
    public IQuestionRepository Questions { get; }
    public IExamPaperRepository ExamPapers { get; }
    public IGenericRepository<ExamPaperQuestion> ExamPaperQuestions { get; }
    public IGenericRepository<ExamPeriod> ExamPeriods { get; }
    public IExamSessionRepository ExamSessions { get; }
    public IExamRegistrationRepository ExamRegistrations { get; }
    public IScoreAuditLogRepository ScoreAuditLogs { get; }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);

    public async Task BeginTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction is null)
        {
            _transaction = await _context.Database.BeginTransactionAsync(ct);
        }
    }

    public async Task CommitTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction is not null)
        {
            await _transaction.CommitAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction is not null)
        {
            await _transaction.RollbackAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task<bool> CanConnectAsync(CancellationToken ct = default)
        => await _context.Database.CanConnectAsync(ct);

    public async Task MigrateAsync(CancellationToken ct = default)
        => await _context.Database.MigrateAsync(ct);

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        if (_transaction is not null)
        {
            await _transaction.DisposeAsync();
        }
        await _context.DisposeAsync();
    }
}

public class UnitOfWorkFactory : IUnitOfWorkFactory
{
    private readonly IDbContextFactory<ExamDbContext> _contextFactory;

    public UnitOfWorkFactory(IDbContextFactory<ExamDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public IUnitOfWork Create() => new UnitOfWork(_contextFactory.CreateDbContext());
}
