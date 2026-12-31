using System.Linq.Expressions;
using ExamManagement.Models.Entities;
using ExamManagement.Models.Enums;

namespace ExamManagement.DAL.Interfaces;

public interface IGenericRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<T>> GetAllAsync(CancellationToken ct = default);
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);
    IQueryable<T> Query();
    Task AddAsync(T entity, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<T> entities, CancellationToken ct = default);
    void Update(T entity);
    void Remove(T entity);
    void RemoveRange(IEnumerable<T> entities);
}

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByUsernameWithProfilesAsync(string username, CancellationToken ct = default);
}

public interface IStudentRepository : IGenericRepository<Student>
{
    Task<List<Student>> GetAllWithClassAndUserAsync(int? classId = null, string? keyword = null, CancellationToken ct = default);
    Task<Student?> GetDetailAsync(int id, CancellationToken ct = default);
}

public interface ILecturerRepository : IGenericRepository<Lecturer>
{
    Task<List<Lecturer>> GetAllWithUserAsync(string? keyword = null, CancellationToken ct = default);
}

public interface ISubjectRepository : IGenericRepository<Subject>
{
    Task<List<Subject>> GetAllWithStatsAsync(string? keyword = null, CancellationToken ct = default);
    Task<Subject?> GetWithChaptersAsync(int id, CancellationToken ct = default);
}

public interface IQuestionRepository : IGenericRepository<Question>
{
    Task<List<Question>> SearchAsync(
        int? subjectId,
        int? chapterId,
        QuestionType? questionType,
        DifficultyLevel? difficulty,
        string? keyword,
        bool onlyActive,
        CancellationToken ct = default);
}

public interface IExamPaperRepository : IGenericRepository<ExamPaper>
{
    Task<List<ExamPaper>> GetAllWithMetadataAsync(int? subjectId = null, CancellationToken ct = default);
    Task<ExamPaper?> GetFullPaperAsync(int id, CancellationToken ct = default);
}

public interface IExamSessionRepository : IGenericRepository<ExamSession>
{
    Task<List<ExamSession>> GetAllWithDetailsAsync(int? periodId = null, int? subjectId = null, CancellationToken ct = default);
    Task<ExamSession?> GetDetailAsync(int id, CancellationToken ct = default);
    Task<List<ExamSession>> GetOverlappingSessionsAsync(DateTime examDate, TimeSpan startTime, TimeSpan endTime, int? excludeSessionId = null, CancellationToken ct = default);
    Task<List<ExamSession>> GetProctorSessionsAsync(int lecturerId, int? periodId = null, CancellationToken ct = default);
}

public interface IExamRegistrationRepository : IGenericRepository<ExamRegistration>
{
    Task<List<ExamRegistration>> GetBySessionWithStudentsAsync(int sessionId, CancellationToken ct = default);
    Task<List<ExamRegistration>> GetByStudentWithDetailsAsync(int studentId, int? periodId = null, CancellationToken ct = default);
    Task<List<ExamRegistration>> GetOverlappingStudentRegistrationsAsync(
        IEnumerable<int> studentIds,
        DateTime examDate,
        TimeSpan startTime,
        TimeSpan endTime,
        int excludeSessionId,
        CancellationToken ct = default);
    Task<List<ExamRegistration>> GetSamePeriodSubjectRegistrationsAsync(
        IEnumerable<int> studentIds,
        int examPeriodId,
        int subjectId,
        int excludeSessionId,
        CancellationToken ct = default);
    Task<List<ExamRegistration>> GetAllForStatisticsAsync(int? periodId = null, int? subjectId = null, int? classId = null, CancellationToken ct = default);
}

public interface IScoreAuditLogRepository : IGenericRepository<ScoreAuditLog>
{
    Task<List<ScoreAuditLog>> GetBySessionAsync(int sessionId, CancellationToken ct = default);
    Task<List<ScoreAuditLog>> GetByRegistrationAsync(int registrationId, CancellationToken ct = default);
}

public interface IUnitOfWork : IDisposable, IAsyncDisposable
{
    IUserRepository Users { get; }
    IGenericRepository<StudentClass> StudentClasses { get; }
    IStudentRepository Students { get; }
    ILecturerRepository Lecturers { get; }
    ISubjectRepository Subjects { get; }
    IGenericRepository<Chapter> Chapters { get; }
    IGenericRepository<ExamRoom> ExamRooms { get; }
    IQuestionRepository Questions { get; }
    IExamPaperRepository ExamPapers { get; }
    IGenericRepository<ExamPaperQuestion> ExamPaperQuestions { get; }
    IGenericRepository<ExamPeriod> ExamPeriods { get; }
    IExamSessionRepository ExamSessions { get; }
    IExamRegistrationRepository ExamRegistrations { get; }
    IScoreAuditLogRepository ScoreAuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task BeginTransactionAsync(CancellationToken ct = default);
    Task CommitTransactionAsync(CancellationToken ct = default);
    Task RollbackTransactionAsync(CancellationToken ct = default);
    Task<bool> CanConnectAsync(CancellationToken ct = default);
    Task MigrateAsync(CancellationToken ct = default);
}

public interface IUnitOfWorkFactory
{
    IUnitOfWork Create();
}
