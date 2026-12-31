using ExamManagement.Models.Enums;

namespace ExamManagement.Models.DTOs;

public static class ScoreClassificationHelper
{
    public static bool IsPassed(decimal? score, AttendanceStatus status, decimal passScore = 5.0m)
    {
        if (status != AttendanceStatus.Attended || !score.HasValue)
        {
            return false;
        }
        return score.Value >= passScore;
    }

    public static string GetPassFailText(decimal? score, AttendanceStatus status, decimal passScore = 5.0m)
    {
        if (status == AttendanceStatus.Registered)
        {
            return "Chưa thi";
        }
        if (status == AttendanceStatus.Absent)
        {
            return "Rớt (Vắng thi)";
        }
        if (status == AttendanceStatus.Suspended)
        {
            return "Rớt (Đình chỉ)";
        }
        if (!score.HasValue)
        {
            return "Chưa chấm";
        }
        return score.Value >= passScore ? "Đậu" : "Rớt";
    }

    public static string GetClassification(decimal? score, AttendanceStatus status)
    {
        if (status == AttendanceStatus.Registered) return "Chưa thi";
        if (status == AttendanceStatus.Absent) return "Vắng thi";
        if (status == AttendanceStatus.Suspended) return "Đình chỉ";
        if (!score.HasValue) return "Chưa chấm";

        return score.Value switch
        {
            >= 9.0m => "Xuất sắc",
            >= 8.0m => "Giỏi",
            >= 6.5m => "Khá",
            >= 5.0m => "Trung bình",
            _ => "Yếu"
        };
    }
}

public class GradeEntryDto
{
    public int ExamRegistrationId { get; set; }
    public int StudentId { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public string StudentCode { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string ClassCode { get; set; } = string.Empty;
    public AttendanceStatus AttendanceStatus { get; set; }
    public string AttendanceStatusDisplay => AttendanceStatus.ToVietnamese();
    public decimal? Score { get; set; }
    public decimal PassScore { get; set; } = 5.0m;
    public string PassFail => ScoreClassificationHelper.GetPassFailText(Score, AttendanceStatus, PassScore);
    public string Classification => ScoreClassificationHelper.GetClassification(Score, AttendanceStatus);
    public string? Note { get; set; }
    public bool HasAuditHistory { get; set; }
}

public class UpdateGradeItemDto
{
    public int ExamRegistrationId { get; set; }
    public AttendanceStatus AttendanceStatus { get; set; }
    public decimal? Score { get; set; }
    public string? Note { get; set; }
}

public class SaveGradesRequest
{
    public int ExamSessionId { get; set; }
    public int ChangedByUserId { get; set; }
    public string? ChangeReason { get; set; }
    public List<UpdateGradeItemDto> Items { get; set; } = new();
}

public class ScoreAuditLogDto
{
    public int Id { get; set; }
    public int ExamRegistrationId { get; set; }
    public string SessionCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public string StudentCode { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public decimal? OldScore { get; set; }
    public decimal? NewScore { get; set; }
    public AttendanceStatus OldStatus { get; set; }
    public AttendanceStatus NewStatus { get; set; }
    public string OldStatusDisplay => OldStatus.ToVietnamese();
    public string NewStatusDisplay => NewStatus.ToVietnamese();
    public string Reason { get; set; } = string.Empty;
    public string ChangedByName { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; }
}

public class StudentResultDto
{
    public int ExamRegistrationId { get; set; }
    public string PeriodName { get; set; } = string.Empty;
    public string AcademicYear { get; set; } = string.Empty;
    public string Semester { get; set; } = string.Empty;
    public string SessionCode { get; set; } = string.Empty;
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public int Credits { get; set; }
    public DateTime ExamDate { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public AttendanceStatus AttendanceStatus { get; set; }
    public string AttendanceStatusDisplay => AttendanceStatus.ToVietnamese();
    public decimal? Score { get; set; }
    public decimal PassScore { get; set; } = 5.0m;
    public bool IsPassed => ScoreClassificationHelper.IsPassed(Score, AttendanceStatus, PassScore);
    public string PassFail => ScoreClassificationHelper.GetPassFailText(Score, AttendanceStatus, PassScore);
    public string Classification => ScoreClassificationHelper.GetClassification(Score, AttendanceStatus);
    public bool IsScoreLocked { get; set; }
    public string? Note { get; set; }
}
