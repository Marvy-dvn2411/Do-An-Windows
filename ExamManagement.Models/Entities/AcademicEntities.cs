using ExamManagement.Models.Enums;

namespace ExamManagement.Models.Entities;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public Student? StudentProfile { get; set; }
    public Lecturer? LecturerProfile { get; set; }
    public ICollection<ScoreAuditLog> ScoreChanges { get; set; } = new List<ScoreAuditLog>();
}

public class StudentClass
{
    public int Id { get; set; }
    public string ClassCode { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string AcademicYear { get; set; } = string.Empty;

    public ICollection<Student> Students { get; set; } = new List<Student>();
}

public class Student
{
    public int Id { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; } = "Nam";
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public int ClassId { get; set; }
    public int? UserId { get; set; }

    public StudentClass? StudentClass { get; set; }
    public User? User { get; set; }
    public ICollection<ExamRegistration> ExamRegistrations { get; set; } = new List<ExamRegistration>();
}

public class Lecturer
{
    public int Id { get; set; }
    public string LecturerCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Degree { get; set; } = "Thạc sĩ";
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public int? UserId { get; set; }

    public User? User { get; set; }
    public ICollection<Question> AuthoredQuestions { get; set; } = new List<Question>();
    public ICollection<ExamPaper> AuthoredPapers { get; set; } = new List<ExamPaper>();
    public ICollection<ExamSession> Proctor1Sessions { get; set; } = new List<ExamSession>();
    public ICollection<ExamSession> Proctor2Sessions { get; set; } = new List<ExamSession>();
}

public class Subject
{
    public int Id { get; set; }
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public int Credits { get; set; } = 3;
    public decimal PassScore { get; set; } = 5.0m;
    public string? Description { get; set; }

    public ICollection<Chapter> Chapters { get; set; } = new List<Chapter>();
    public ICollection<Question> Questions { get; set; } = new List<Question>();
    public ICollection<ExamPaper> ExamPapers { get; set; } = new List<ExamPaper>();
    public ICollection<ExamSession> ExamSessions { get; set; } = new List<ExamSession>();
}

public class Chapter
{
    public int Id { get; set; }
    public int SubjectId { get; set; }
    public int ChapterNumber { get; set; }
    public string Title { get; set; } = string.Empty;

    public Subject? Subject { get; set; }
    public ICollection<Question> Questions { get; set; } = new List<Question>();
}

public class ExamRoom
{
    public int Id { get; set; }
    public string RoomCode { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public string Building { get; set; } = string.Empty;
    public int Capacity { get; set; } = 30;
    public bool IsActive { get; set; } = true;

    public ICollection<ExamSession> ExamSessions { get; set; } = new List<ExamSession>();
}
