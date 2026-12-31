using ExamManagement.Models.Enums;

namespace ExamManagement.Models.Entities;

public class Question
{
    public int Id { get; set; }
    public int SubjectId { get; set; }
    public int? ChapterId { get; set; }
    public QuestionType QuestionType { get; set; } = QuestionType.MultipleChoice;
    public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Medium;
    public string Content { get; set; } = string.Empty;
    public string? OptionA { get; set; }
    public string? OptionB { get; set; }
    public string? OptionC { get; set; }
    public string? OptionD { get; set; }
    public string? CorrectOption { get; set; } // "A", "B", "C", "D"
    public string? EssayAnswerGuide { get; set; }
    public decimal DefaultPoint { get; set; } = 1.0m;
    public int? CreatedByLecturerId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public bool IsActive { get; set; } = true;

    public Subject? Subject { get; set; }
    public Chapter? Chapter { get; set; }
    public Lecturer? CreatedByLecturer { get; set; }
    public ICollection<ExamPaperQuestion> ExamPaperQuestions { get; set; } = new List<ExamPaperQuestion>();
}

public class ExamPaper
{
    public int Id { get; set; }
    public string PaperCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int SubjectId { get; set; }
    public int DurationMinutes { get; set; } = 60;
    public decimal TotalScore { get; set; } = 10.0m;
    public string AcademicYear { get; set; } = "2026-2027";
    public string Semester { get; set; } = "Học kỳ 1";
    public int? ParentPaperId { get; set; }
    public int? CreatedByLecturerId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public ExamPaperStatus Status { get; set; } = ExamPaperStatus.Draft;

    public Subject? Subject { get; set; }
    public ExamPaper? ParentPaper { get; set; }
    public Lecturer? CreatedByLecturer { get; set; }
    public ICollection<ExamPaper> ChildVariants { get; set; } = new List<ExamPaper>();
    public ICollection<ExamPaperQuestion> ExamPaperQuestions { get; set; } = new List<ExamPaperQuestion>();
    public ICollection<ExamSession> ExamSessions { get; set; } = new List<ExamSession>();
}

public class ExamPaperQuestion
{
    public int Id { get; set; }
    public int ExamPaperId { get; set; }
    public int QuestionId { get; set; }
    public int OrderIndex { get; set; }
    public decimal Point { get; set; } = 1.0m;
    /// <summary>
    /// Lưu thứ tự trộn của 4 phương án gốc, ví dụ "B,D,A,C" nghĩa là A mới = B gốc, B mới = D gốc...
    /// Mặc định "A,B,C,D".
    /// </summary>
    public string ShuffledOptionOrder { get; set; } = "A,B,C,D";

    public ExamPaper? ExamPaper { get; set; }
    public Question? Question { get; set; }
}

public class ExamPeriod
{
    public int Id { get; set; }
    public string PeriodCode { get; set; } = string.Empty;
    public string PeriodName { get; set; } = string.Empty;
    public string AcademicYear { get; set; } = "2026-2027";
    public string Semester { get; set; } = "Học kỳ 1";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<ExamSession> ExamSessions { get; set; } = new List<ExamSession>();
}

public class ExamSession
{
    public int Id { get; set; }
    public string SessionCode { get; set; } = string.Empty;
    public int ExamPeriodId { get; set; }
    public int SubjectId { get; set; }
    public int ExamRoomId { get; set; }
    public int? ExamPaperId { get; set; }
    public DateTime ExamDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public int Proctor1Id { get; set; }
    public int? Proctor2Id { get; set; }
    public bool IsScoreLocked { get; set; }
    public DateTime? LockedAt { get; set; }
    public int? LockedByUserId { get; set; }
    public string? Note { get; set; }

    public ExamPeriod? ExamPeriod { get; set; }
    public Subject? Subject { get; set; }
    public ExamRoom? ExamRoom { get; set; }
    public ExamPaper? ExamPaper { get; set; }
    public Lecturer? Proctor1 { get; set; }
    public Lecturer? Proctor2 { get; set; }
    public User? LockedByUser { get; set; }
    public ICollection<ExamRegistration> Registrations { get; set; } = new List<ExamRegistration>();
}

public class ExamRegistration
{
    public int Id { get; set; }
    public int ExamSessionId { get; set; }
    public int StudentId { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public AttendanceStatus AttendanceStatus { get; set; } = AttendanceStatus.Registered;
    public decimal? Score { get; set; }
    public string? Note { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public ExamSession? ExamSession { get; set; }
    public Student? Student { get; set; }
    public ICollection<ScoreAuditLog> AuditLogs { get; set; } = new List<ScoreAuditLog>();
}

public class ScoreAuditLog
{
    public int Id { get; set; }
    public int ExamRegistrationId { get; set; }
    public decimal? OldScore { get; set; }
    public decimal? NewScore { get; set; }
    public AttendanceStatus OldStatus { get; set; }
    public AttendanceStatus NewStatus { get; set; }
    public string Reason { get; set; } = string.Empty;
    public int ChangedByUserId { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.Now;

    public ExamRegistration? ExamRegistration { get; set; }
    public User? ChangedByUser { get; set; }
}
