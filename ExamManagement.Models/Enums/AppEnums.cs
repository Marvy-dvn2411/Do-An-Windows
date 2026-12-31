namespace ExamManagement.Models.Enums;

public enum UserRole
{
    Admin = 1,
    AcademicAffairs = 2,
    Lecturer = 3,
    Student = 4
}

public enum QuestionType
{
    MultipleChoice = 1,
    Essay = 2
}

public enum DifficultyLevel
{
    Easy = 1,
    Medium = 2,
    Hard = 3
}

public enum ExamPaperStatus
{
    Draft = 1,
    Approved = 2,
    Archived = 3
}

public enum AttendanceStatus
{
    Registered = 0,
    Attended = 1,
    Absent = 2,
    Suspended = 3
}

public static class EnumExtensions
{
    public static string ToVietnamese(this UserRole role) => role switch
    {
        UserRole.Admin => "Quản trị viên",
        UserRole.AcademicAffairs => "Giáo vụ",
        UserRole.Lecturer => "Giảng viên",
        UserRole.Student => "Sinh viên",
        _ => role.ToString()
    };

    public static string ToVietnamese(this QuestionType type) => type switch
    {
        QuestionType.MultipleChoice => "Trắc nghiệm",
        QuestionType.Essay => "Tự luận",
        _ => type.ToString()
    };

    public static string ToVietnamese(this DifficultyLevel difficulty) => difficulty switch
    {
        DifficultyLevel.Easy => "Dễ",
        DifficultyLevel.Medium => "Trung bình",
        DifficultyLevel.Hard => "Khó",
        _ => difficulty.ToString()
    };

    public static string ToVietnamese(this ExamPaperStatus status) => status switch
    {
        ExamPaperStatus.Draft => "Bản nháp",
        ExamPaperStatus.Approved => "Đã duyệt",
        ExamPaperStatus.Archived => "Lưu trữ",
        _ => status.ToString()
    };

    public static string ToVietnamese(this AttendanceStatus status) => status switch
    {
        AttendanceStatus.Registered => "Chưa thi",
        AttendanceStatus.Attended => "Có mặt",
        AttendanceStatus.Absent => "Vắng thi",
        AttendanceStatus.Suspended => "Đình chỉ thi",
        _ => status.ToString()
    };
}
