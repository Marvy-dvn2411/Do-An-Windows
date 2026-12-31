using ExamManagement.Models.Enums;

namespace ExamManagement.Models.DTOs;

public class ExamPeriodDto
{
    public int Id { get; set; }
    public string PeriodCode { get; set; } = string.Empty;
    public string PeriodName { get; set; } = string.Empty;
    public string AcademicYear { get; set; } = string.Empty;
    public string Semester { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; } = true;
    public int SessionCount { get; set; }
    public string DisplayName => $"{PeriodCode} - {PeriodName} ({AcademicYear})";
}

public class ExamSessionDto
{
    public int Id { get; set; }
    public string SessionCode { get; set; } = string.Empty;
    public int ExamPeriodId { get; set; }
    public string PeriodName { get; set; } = string.Empty;
    public int SubjectId { get; set; }
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public int ExamRoomId { get; set; }
    public string RoomCode { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public int RoomCapacity { get; set; }
    public int? ExamPaperId { get; set; }
    public string? ExamPaperCode { get; set; }
    public DateTime ExamDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string TimeRange => $"{StartTime:hh\\:mm} - {EndTime:hh\\:mm}";
    public int Proctor1Id { get; set; }
    public string Proctor1Name { get; set; } = string.Empty;
    public int? Proctor2Id { get; set; }
    public string? Proctor2Name { get; set; }
    public int RegisteredCount { get; set; }
    public string CapacityUsage => $"{RegisteredCount}/{RoomCapacity}";
    public bool IsScoreLocked { get; set; }
    public string LockStatusDisplay => IsScoreLocked ? "Đã khóa điểm" : "Đang mở";
    public string? Note { get; set; }
    public string DisplayName => $"{SessionCode} | {SubjectName} | {ExamDate:dd/MM/yyyy} {TimeRange} | {RoomCode}";
}

public class SaveExamSessionRequest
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
    public string? Note { get; set; }
}

public class ConflictItem
{
    public string ConflictType { get; set; } = string.Empty; // Room, Proctor, Student, Capacity, Time
    public string Message { get; set; } = string.Empty;
}

public class ScheduleConflictResult
{
    public bool HasConflicts => Conflicts.Count > 0;
    public List<ConflictItem> Conflicts { get; set; } = new();
}

public class ExamRegistrationDto
{
    public int Id { get; set; }
    public int ExamSessionId { get; set; }
    public int StudentId { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string ClassCode { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public Enums.AttendanceStatus AttendanceStatus { get; set; }
    public string AttendanceStatusDisplay => AttendanceStatus.ToVietnamese();
    public decimal? Score { get; set; }
    public string? Note { get; set; }
}

public class AutoAssignStudentsRequest
{
    public int ExamSessionId { get; set; }
    public int? ClassId { get; set; }
    public List<int>? SpecificStudentIds { get; set; }
    public string SeatPrefix { get; set; } = "SBD";
}

public class AutoAssignStudentsResult
{
    public int AssignedCount { get; set; }
    public List<string> SkippedReasons { get; set; } = new();
}

public class ProctorScheduleDto
{
    public int ExamSessionId { get; set; }
    public string SessionCode { get; set; } = string.Empty;
    public string PeriodName { get; set; } = string.Empty;
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public DateTime ExamDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string TimeRange => $"{StartTime:hh\\:mm} - {EndTime:hh\\:mm}";
    public string RoomCode { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public string Building { get; set; } = string.Empty;
    public string RoleInRoom { get; set; } = string.Empty; // Giám thị 1 / Giám thị 2
    public string CoProctorName { get; set; } = string.Empty;
    public int StudentCount { get; set; }
}

public class StudentScheduleDto
{
    public int ExamRegistrationId { get; set; }
    public string SessionCode { get; set; } = string.Empty;
    public string PeriodName { get; set; } = string.Empty;
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public int Credits { get; set; }
    public DateTime ExamDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string TimeRange => $"{StartTime:hh\\:mm} - {EndTime:hh\\:mm}";
    public string RoomCode { get; set; } = string.Empty;
    public string Building { get; set; } = string.Empty;
    public string SeatNumber { get; set; } = string.Empty;
    public string ProctorInfo { get; set; } = string.Empty;
}
