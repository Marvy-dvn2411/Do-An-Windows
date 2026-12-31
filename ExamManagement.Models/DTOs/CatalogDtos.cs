namespace ExamManagement.Models.DTOs;

public class StudentClassDto
{
    public int Id { get; set; }
    public string ClassCode { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string AcademicYear { get; set; } = string.Empty;
    public int StudentCount { get; set; }
}

public class StudentDto
{
    public int Id { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; } = "Nam";
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public int ClassId { get; set; }
    public string ClassCode { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public int? UserId { get; set; }
    public string? Username { get; set; }
}

public class LecturerDto
{
    public int Id { get; set; }
    public string LecturerCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Degree { get; set; } = "Thạc sĩ";
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public int? UserId { get; set; }
    public string? Username { get; set; }
}

public class SubjectDto
{
    public int Id { get; set; }
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public int Credits { get; set; } = 3;
    public decimal PassScore { get; set; } = 5.0m;
    public string? Description { get; set; }
    public int ChapterCount { get; set; }
    public int QuestionCount { get; set; }
}

public class ChapterDto
{
    public int Id { get; set; }
    public int SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public int ChapterNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string DisplayName => $"Chương {ChapterNumber}: {Title}";
}

public class ExamRoomDto
{
    public int Id { get; set; }
    public string RoomCode { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public string Building { get; set; } = string.Empty;
    public int Capacity { get; set; } = 30;
    public bool IsActive { get; set; } = true;
    public string StatusDisplay => IsActive ? "Sẵn sàng" : "Ngưng dùng";
    public string DisplayName => $"{RoomCode} - {RoomName} (Sức chứa: {Capacity})";
}
