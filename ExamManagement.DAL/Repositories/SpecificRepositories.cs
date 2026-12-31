using ExamManagement.DAL.Context;
using ExamManagement.DAL.Interfaces;
using ExamManagement.Models.Entities;
using ExamManagement.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ExamManagement.DAL.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(ExamDbContext context) : base(context) { }

    public async Task<User?> GetByUsernameWithProfilesAsync(string username, CancellationToken ct = default)
    {
        return await DbSet
            .Include(u => u.StudentProfile)
            .Include(u => u.LecturerProfile)
            .FirstOrDefaultAsync(u => u.Username == username, ct);
    }
}

public class StudentRepository : GenericRepository<Student>, IStudentRepository
{
    public StudentRepository(ExamDbContext context) : base(context) { }

    public async Task<List<Student>> GetAllWithClassAndUserAsync(int? classId = null, string? keyword = null, CancellationToken ct = default)
    {
        var query = DbSet
            .AsNoTracking()
            .Include(s => s.StudentClass)
            .Include(s => s.User)
            .AsQueryable();

        if (classId.HasValue && classId.Value > 0)
        {
            query = query.Where(s => s.ClassId == classId.Value);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(s =>
                s.StudentCode.Contains(kw) ||
                s.FullName.Contains(kw) ||
                (s.Email != null && s.Email.Contains(kw)));
        }

        return await query.OrderBy(s => s.StudentCode).ToListAsync(ct);
    }

    public async Task<Student?> GetDetailAsync(int id, CancellationToken ct = default)
    {
        return await DbSet
            .Include(s => s.StudentClass)
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == id, ct);
    }
}

public class LecturerRepository : GenericRepository<Lecturer>, ILecturerRepository
{
    public LecturerRepository(ExamDbContext context) : base(context) { }

    public async Task<List<Lecturer>> GetAllWithUserAsync(string? keyword = null, CancellationToken ct = default)
    {
        var query = DbSet
            .AsNoTracking()
            .Include(l => l.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(l =>
                l.LecturerCode.Contains(kw) ||
                l.FullName.Contains(kw) ||
                l.Department.Contains(kw));
        }

        return await query.OrderBy(l => l.LecturerCode).ToListAsync(ct);
    }
}

public class SubjectRepository : GenericRepository<Subject>, ISubjectRepository
{
    public SubjectRepository(ExamDbContext context) : base(context) { }

    public async Task<List<Subject>> GetAllWithStatsAsync(string? keyword = null, CancellationToken ct = default)
    {
        var query = DbSet
            .AsNoTracking()
            .Include(s => s.Chapters)
            .Include(s => s.Questions)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(s => s.SubjectCode.Contains(kw) || s.SubjectName.Contains(kw));
        }

        return await query.OrderBy(s => s.SubjectCode).ToListAsync(ct);
    }

    public async Task<Subject?> GetWithChaptersAsync(int id, CancellationToken ct = default)
    {
        return await DbSet
            .Include(s => s.Chapters.OrderBy(c => c.ChapterNumber))
            .FirstOrDefaultAsync(s => s.Id == id, ct);
    }
}

public class QuestionRepository : GenericRepository<Question>, IQuestionRepository
{
    public QuestionRepository(ExamDbContext context) : base(context) { }

    public async Task<List<Question>> SearchAsync(
        int? subjectId,
        int? chapterId,
        QuestionType? questionType,
        DifficultyLevel? difficulty,
        string? keyword,
        bool onlyActive,
        CancellationToken ct = default)
    {
        var query = DbSet
            .AsNoTracking()
            .Include(q => q.Subject)
            .Include(q => q.Chapter)
            .Include(q => q.CreatedByLecturer)
            .AsQueryable();

        if (onlyActive)
        {
            query = query.Where(q => q.IsActive);
        }

        if (subjectId.HasValue && subjectId.Value > 0)
        {
            query = query.Where(q => q.SubjectId == subjectId.Value);
        }

        if (chapterId.HasValue && chapterId.Value > 0)
        {
            query = query.Where(q => q.ChapterId == chapterId.Value);
        }

        if (questionType.HasValue)
        {
            query = query.Where(q => q.QuestionType == questionType.Value);
        }

        if (difficulty.HasValue)
        {
            query = query.Where(q => q.Difficulty == difficulty.Value);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(q => q.Content.Contains(kw));
        }

        return await query.OrderByDescending(q => q.Id).ToListAsync(ct);
    }
}

public class ExamPaperRepository : GenericRepository<ExamPaper>, IExamPaperRepository
{
    public ExamPaperRepository(ExamDbContext context) : base(context) { }

    public async Task<List<ExamPaper>> GetAllWithMetadataAsync(int? subjectId = null, CancellationToken ct = default)
    {
        var query = DbSet
            .AsNoTracking()
            .Include(p => p.Subject)
            .Include(p => p.ParentPaper)
            .Include(p => p.CreatedByLecturer)
            .Include(p => p.ExamPaperQuestions)
            .AsQueryable();

        if (subjectId.HasValue && subjectId.Value > 0)
        {
            query = query.Where(p => p.SubjectId == subjectId.Value);
        }

        return await query.OrderByDescending(p => p.CreatedAt).ToListAsync(ct);
    }

    public async Task<ExamPaper?> GetFullPaperAsync(int id, CancellationToken ct = default)
    {
        return await DbSet
            .Include(p => p.Subject)
            .Include(p => p.ParentPaper)
            .Include(p => p.CreatedByLecturer)
            .Include(p => p.ExamPaperQuestions)
                .ThenInclude(pq => pq.Question!)
                    .ThenInclude(q => q.Chapter)
            .FirstOrDefaultAsync(p => p.Id == id, ct);
    }
}

public class ExamSessionRepository : GenericRepository<ExamSession>, IExamSessionRepository
{
    public ExamSessionRepository(ExamDbContext context) : base(context) { }

    public async Task<List<ExamSession>> GetAllWithDetailsAsync(int? periodId = null, int? subjectId = null, CancellationToken ct = default)
    {
        var query = DbSet
            .AsNoTracking()
            .Include(s => s.ExamPeriod)
            .Include(s => s.Subject)
            .Include(s => s.ExamRoom)
            .Include(s => s.ExamPaper)
            .Include(s => s.Proctor1)
            .Include(s => s.Proctor2)
            .Include(s => s.Registrations)
            .AsQueryable();

        if (periodId.HasValue && periodId.Value > 0)
        {
            query = query.Where(s => s.ExamPeriodId == periodId.Value);
        }

        if (subjectId.HasValue && subjectId.Value > 0)
        {
            query = query.Where(s => s.SubjectId == subjectId.Value);
        }

        var list = await query
            .OrderByDescending(s => s.ExamDate)
            .ToListAsync(ct);

        return list
            .OrderByDescending(s => s.ExamDate)
            .ThenBy(s => s.StartTime)
            .ToList();
    }

    public async Task<ExamSession?> GetDetailAsync(int id, CancellationToken ct = default)
    {
        return await DbSet
            .Include(s => s.ExamPeriod)
            .Include(s => s.Subject)
            .Include(s => s.ExamRoom)
            .Include(s => s.ExamPaper)
            .Include(s => s.Proctor1)
            .Include(s => s.Proctor2)
            .Include(s => s.Registrations)
                .ThenInclude(r => r.Student!)
                    .ThenInclude(st => st.StudentClass)
            .FirstOrDefaultAsync(s => s.Id == id, ct);
    }

    public async Task<List<ExamSession>> GetOverlappingSessionsAsync(
        DateTime examDate,
        TimeSpan startTime,
        TimeSpan endTime,
        int? excludeSessionId = null,
        CancellationToken ct = default)
    {
        var dateOnly = examDate.Date;
        var query = DbSet
            .AsNoTracking()
            .Include(s => s.ExamRoom)
            .Include(s => s.Proctor1)
            .Include(s => s.Proctor2)
            .Include(s => s.Subject)
            .Where(s => s.ExamDate == dateOnly);

        if (excludeSessionId.HasValue && excludeSessionId.Value > 0)
        {
            query = query.Where(s => s.Id != excludeSessionId.Value);
        }

        var sameDaySessions = await query.ToListAsync(ct);
        return sameDaySessions
            .Where(s => s.StartTime < endTime && s.EndTime > startTime)
            .ToList();
    }

    public async Task<List<ExamSession>> GetProctorSessionsAsync(int lecturerId, int? periodId = null, CancellationToken ct = default)
    {
        var query = DbSet
            .AsNoTracking()
            .Include(s => s.ExamPeriod)
            .Include(s => s.Subject)
            .Include(s => s.ExamRoom)
            .Include(s => s.Proctor1)
            .Include(s => s.Proctor2)
            .Include(s => s.Registrations)
            .Where(s => s.Proctor1Id == lecturerId || s.Proctor2Id == lecturerId);

        if (periodId.HasValue && periodId.Value > 0)
        {
            query = query.Where(s => s.ExamPeriodId == periodId.Value);
        }

        var list = await query
            .OrderBy(s => s.ExamDate)
            .ToListAsync(ct);

        return list
            .OrderBy(s => s.ExamDate)
            .ThenBy(s => s.StartTime)
            .ToList();
    }
}

public class ExamRegistrationRepository : GenericRepository<ExamRegistration>, IExamRegistrationRepository
{
    public ExamRegistrationRepository(ExamDbContext context) : base(context) { }

    public async Task<List<ExamRegistration>> GetBySessionWithStudentsAsync(int sessionId, CancellationToken ct = default)
    {
        return await DbSet
            .Include(r => r.Student!)
                .ThenInclude(st => st.StudentClass)
            .Include(r => r.ExamSession!)
                .ThenInclude(s => s.Subject)
            .Include(r => r.AuditLogs)
            .Where(r => r.ExamSessionId == sessionId)
            .OrderBy(r => r.SeatNumber)
            .ThenBy(r => r.Student!.StudentCode)
            .ToListAsync(ct);
    }

    public async Task<List<ExamRegistration>> GetByStudentWithDetailsAsync(int studentId, int? periodId = null, CancellationToken ct = default)
    {
        var query = DbSet
            .AsNoTracking()
            .Include(r => r.ExamSession!)
                .ThenInclude(s => s.ExamPeriod)
            .Include(r => r.ExamSession!)
                .ThenInclude(s => s.Subject)
            .Include(r => r.ExamSession!)
                .ThenInclude(s => s.ExamRoom)
            .Include(r => r.ExamSession!)
                .ThenInclude(s => s.Proctor1)
            .Include(r => r.ExamSession!)
                .ThenInclude(s => s.Proctor2)
            .Where(r => r.StudentId == studentId);

        if (periodId.HasValue && periodId.Value > 0)
        {
            query = query.Where(r => r.ExamSession!.ExamPeriodId == periodId.Value);
        }

        var list = await query
            .OrderByDescending(r => r.ExamSession!.ExamDate)
            .ToListAsync(ct);

        return list
            .OrderByDescending(r => r.ExamSession!.ExamDate)
            .ThenBy(r => r.ExamSession!.StartTime)
            .ToList();
    }

    public async Task<List<ExamRegistration>> GetOverlappingStudentRegistrationsAsync(
        IEnumerable<int> studentIds,
        DateTime examDate,
        TimeSpan startTime,
        TimeSpan endTime,
        int excludeSessionId,
        CancellationToken ct = default)
    {
        var idList = studentIds.Distinct().ToList();
        if (idList.Count == 0) return new List<ExamRegistration>();

        var dateOnly = examDate.Date;
        var sameDayRegs = await DbSet
            .AsNoTracking()
            .Include(r => r.Student)
            .Include(r => r.ExamSession!)
                .ThenInclude(s => s.Subject)
            .Include(r => r.ExamSession!)
                .ThenInclude(s => s.ExamRoom)
            .Where(r =>
                idList.Contains(r.StudentId) &&
                r.ExamSessionId != excludeSessionId &&
                r.ExamSession!.ExamDate == dateOnly)
            .ToListAsync(ct);

        return sameDayRegs
            .Where(r => r.ExamSession!.StartTime < endTime && r.ExamSession.EndTime > startTime)
            .ToList();
    }

    public async Task<List<ExamRegistration>> GetSamePeriodSubjectRegistrationsAsync(
        IEnumerable<int> studentIds,
        int examPeriodId,
        int subjectId,
        int excludeSessionId,
        CancellationToken ct = default)
    {
        var idList = studentIds.Distinct().ToList();
        if (idList.Count == 0) return new List<ExamRegistration>();

        return await DbSet
            .AsNoTracking()
            .Include(r => r.Student)
            .Include(r => r.ExamSession!)
                .ThenInclude(s => s.Subject)
            .Where(r =>
                idList.Contains(r.StudentId) &&
                r.ExamSessionId != excludeSessionId &&
                r.ExamSession!.ExamPeriodId == examPeriodId &&
                r.ExamSession.SubjectId == subjectId)
            .ToListAsync(ct);
    }

    public async Task<List<ExamRegistration>> GetAllForStatisticsAsync(int? periodId = null, int? subjectId = null, int? classId = null, CancellationToken ct = default)
    {
        var query = DbSet
            .AsNoTracking()
            .Include(r => r.Student!)
                .ThenInclude(st => st.StudentClass)
            .Include(r => r.ExamSession!)
                .ThenInclude(s => s.Subject)
            .Include(r => r.ExamSession!)
                .ThenInclude(s => s.ExamPeriod)
            .AsQueryable();

        if (periodId.HasValue && periodId.Value > 0)
        {
            query = query.Where(r => r.ExamSession!.ExamPeriodId == periodId.Value);
        }

        if (subjectId.HasValue && subjectId.Value > 0)
        {
            query = query.Where(r => r.ExamSession!.SubjectId == subjectId.Value);
        }

        if (classId.HasValue && classId.Value > 0)
        {
            query = query.Where(r => r.Student!.ClassId == classId.Value);
        }

        return await query.ToListAsync(ct);
    }
}

public class ScoreAuditLogRepository : GenericRepository<ScoreAuditLog>, IScoreAuditLogRepository
{
    public ScoreAuditLogRepository(ExamDbContext context) : base(context) { }

    public async Task<List<ScoreAuditLog>> GetBySessionAsync(int sessionId, CancellationToken ct = default)
    {
        return await DbSet
            .AsNoTracking()
            .Include(l => l.ChangedByUser)
            .Include(l => l.ExamRegistration!)
                .ThenInclude(r => r.Student)
            .Include(l => l.ExamRegistration!)
                .ThenInclude(r => r.ExamSession!)
                    .ThenInclude(s => s.Subject)
            .Where(l => l.ExamRegistration!.ExamSessionId == sessionId)
            .OrderByDescending(l => l.ChangedAt)
            .ToListAsync(ct);
    }

    public async Task<List<ScoreAuditLog>> GetByRegistrationAsync(int registrationId, CancellationToken ct = default)
    {
        return await DbSet
            .AsNoTracking()
            .Include(l => l.ChangedByUser)
            .Include(l => l.ExamRegistration!)
                .ThenInclude(r => r.Student)
            .Include(l => l.ExamRegistration!)
                .ThenInclude(r => r.ExamSession!)
                    .ThenInclude(s => s.Subject)
            .Where(l => l.ExamRegistrationId == registrationId)
            .OrderByDescending(l => l.ChangedAt)
            .ToListAsync(ct);
    }
}
