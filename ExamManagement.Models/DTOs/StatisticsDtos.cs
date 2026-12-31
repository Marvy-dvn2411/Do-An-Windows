namespace ExamManagement.Models.DTOs;

public class ReportFilterDto
{
    public int? ExamPeriodId { get; set; }
    public int? SubjectId { get; set; }
    public int? ClassId { get; set; }
}

public class ScoreDistributionBucketDto
{
    public string RangeLabel { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class SubjectPassRateDto
{
    public int SubjectId { get; set; }
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public int TotalStudents { get; set; }
    public int GradedCount { get; set; }
    public int PassedCount { get; set; }
    public int FailedCount { get; set; }
    public int AbsentOrSuspendedCount { get; set; }
    public decimal AverageScore { get; set; }
    public decimal PassRatePercent => GradedCount == 0 ? 0 : Math.Round((decimal)PassedCount * 100m / GradedCount, 2);
}

public class ProctorWorkloadDto
{
    public int LecturerId { get; set; }
    public string LecturerCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int Proctor1Count { get; set; }
    public int Proctor2Count { get; set; }
    public int TotalSessions => Proctor1Count + Proctor2Count;
}

public class DashboardSummaryDto
{
    public int TotalStudents { get; set; }
    public int TotalLecturers { get; set; }
    public int TotalSubjects { get; set; }
    public int TotalRooms { get; set; }
    public int TotalQuestions { get; set; }
    public int TotalExamPapers { get; set; }
    public int TotalExamSessions { get; set; }
    public int UpcomingSessionsCount { get; set; }
    public int TotalGradedEntries { get; set; }
    public int TotalPassedEntries { get; set; }
    public int TotalFailedEntries { get; set; }
    public int TotalAbsentOrSuspended { get; set; }
    public decimal OverallAverageScore { get; set; }
    public decimal OverallPassRatePercent => TotalGradedEntries == 0
        ? 0
        : Math.Round((decimal)TotalPassedEntries * 100m / TotalGradedEntries, 2);

    public List<ScoreDistributionBucketDto> ScoreDistribution { get; set; } = new();
    public List<SubjectPassRateDto> SubjectPassRates { get; set; } = new();
    public List<ProctorWorkloadDto> ProctorWorkloads { get; set; } = new();
}
