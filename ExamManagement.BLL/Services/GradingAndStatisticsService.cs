using ExamManagement.BLL.Interfaces;
using ExamManagement.DAL.Interfaces;
using ExamManagement.Models.DTOs;
using ExamManagement.Models.Entities;
using ExamManagement.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ExamManagement.BLL.Services;

public class GradingService : IGradingService
{
    private readonly IUnitOfWorkFactory _uowFactory;

    public GradingService(IUnitOfWorkFactory uowFactory)
    {
        _uowFactory = uowFactory;
    }

    public async Task<List<GradeEntryDto>> GetGradeEntriesAsync(int sessionId, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var regs = await uow.ExamRegistrations.GetBySessionWithStudentsAsync(sessionId, ct);
        return regs.Select(r => new GradeEntryDto
        {
            ExamRegistrationId = r.Id,
            StudentId = r.StudentId,
            SeatNumber = r.SeatNumber,
            StudentCode = r.Student?.StudentCode ?? string.Empty,
            StudentName = r.Student?.FullName ?? string.Empty,
            ClassCode = r.Student?.StudentClass?.ClassCode ?? string.Empty,
            AttendanceStatus = r.AttendanceStatus,
            Score = r.Score,
            PassScore = r.ExamSession?.Subject?.PassScore ?? 5.0m,
            Note = r.Note,
            HasAuditHistory = r.AuditLogs.Count > 0
        }).ToList();
    }

    public async Task<OperationResult> SaveGradesAsync(SaveGradesRequest request, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var session = await uow.ExamSessions.GetByIdAsync(request.ExamSessionId, ct);
        if (session is null)
        {
            return OperationResult.Fail("Không tìm thấy ca thi.");
        }
        if (session.IsScoreLocked)
        {
            return OperationResult.Fail("Bảng điểm của ca thi này đã bị KHÓA. Chỉ Giáo vụ hoặc Admin mới có thể mở khóa để chỉnh sửa.");
        }

        var regs = await uow.ExamRegistrations.GetBySessionWithStudentsAsync(request.ExamSessionId, ct);
        var regMap = regs.ToDictionary(r => r.Id);

        // Kiểm tra dữ liệu hợp lệ và xem có sửa điểm đã tồn tại hay không
        bool hasModificationToExistingScore = false;
        foreach (var item in request.Items)
        {
            if (!regMap.TryGetValue(item.ExamRegistrationId, out var existing))
            {
                continue;
            }

            decimal? normalizedScore = item.AttendanceStatus switch
            {
                AttendanceStatus.Absent or AttendanceStatus.Suspended => 0.00m,
                AttendanceStatus.Registered => null,
                _ => item.Score.HasValue ? Math.Round(item.Score.Value, 2) : null
            };

            if (normalizedScore.HasValue && (normalizedScore.Value < 0m || normalizedScore.Value > 10m))
            {
                return OperationResult.Fail($"Điểm của sinh viên {existing.Student?.StudentCode} ({existing.Student?.FullName}) phải nằm trong khoảng 0.00 - 10.00.");
            }

            bool wasPreviouslyGraded = existing.Score.HasValue || existing.AttendanceStatus is AttendanceStatus.Absent or AttendanceStatus.Suspended;
            bool changed = existing.Score != normalizedScore || existing.AttendanceStatus != item.AttendanceStatus;
            if (wasPreviouslyGraded && changed)
            {
                hasModificationToExistingScore = true;
            }
        }

        if (hasModificationToExistingScore && string.IsNullOrWhiteSpace(request.ChangeReason))
        {
            return OperationResult.Fail("Bạn đang chỉnh sửa điểm/trạng thái đã nhập trước đó. Vui lòng nhập LÝ DO sửa điểm để lưu vào lịch sử kiểm toán.");
        }

        int updatedCount = 0;
        await uow.BeginTransactionAsync(ct);
        try
        {
            foreach (var item in request.Items)
            {
                if (!regMap.TryGetValue(item.ExamRegistrationId, out var reg))
                {
                    continue;
                }

                decimal? normalizedScore = item.AttendanceStatus switch
                {
                    AttendanceStatus.Absent or AttendanceStatus.Suspended => 0.00m,
                    AttendanceStatus.Registered => null,
                    _ => item.Score.HasValue ? Math.Round(item.Score.Value, 2) : null
                };

                bool scoreOrStatusChanged = reg.Score != normalizedScore || reg.AttendanceStatus != item.AttendanceStatus;
                bool noteChanged = (reg.Note ?? string.Empty) != (item.Note?.Trim() ?? string.Empty);

                if (!scoreOrStatusChanged && !noteChanged)
                {
                    continue;
                }

                if (scoreOrStatusChanged)
                {
                    bool wasPreviouslyGraded = reg.Score.HasValue || reg.AttendanceStatus is AttendanceStatus.Absent or AttendanceStatus.Suspended;
                    if (wasPreviouslyGraded)
                    {
                        await uow.ScoreAuditLogs.AddAsync(new ScoreAuditLog
                        {
                            ExamRegistrationId = reg.Id,
                            OldScore = reg.Score,
                            NewScore = normalizedScore,
                            OldStatus = reg.AttendanceStatus,
                            NewStatus = item.AttendanceStatus,
                            Reason = request.ChangeReason!.Trim(),
                            ChangedByUserId = request.ChangedByUserId,
                            ChangedAt = DateTime.Now
                        }, ct);
                    }
                }

                reg.AttendanceStatus = item.AttendanceStatus;
                reg.Score = normalizedScore;
                reg.Note = item.Note?.Trim();
                reg.UpdatedAt = DateTime.Now;
                uow.ExamRegistrations.Update(reg);
                updatedCount++;
            }

            await uow.SaveChangesAsync(ct);
            await uow.CommitTransactionAsync(ct);
            return OperationResult.Ok(updatedCount > 0 ? $"Đã lưu cập nhật điểm cho {updatedCount} thí sinh." : "Không có thay đổi nào cần lưu.");
        }
        catch
        {
            await uow.RollbackTransactionAsync(ct);
            throw;
        }
    }

    public async Task<OperationResult> SetScoreLockAsync(
        int sessionId,
        bool isLocked,
        int actorUserId,
        UserRole actorRole,
        CancellationToken ct = default)
    {
        if (!isLocked && actorRole is not (UserRole.Admin or UserRole.AcademicAffairs))
        {
            return OperationResult.Fail("Chỉ Giáo vụ hoặc Quản trị viên mới có quyền mở khóa bảng điểm.");
        }

        if (isLocked && actorRole is not (UserRole.Admin or UserRole.AcademicAffairs or UserRole.Lecturer))
        {
            return OperationResult.Fail("Bạn không có quyền khóa bảng điểm.");
        }

        await using var uow = _uowFactory.Create();
        var session = await uow.ExamSessions.GetByIdAsync(sessionId, ct);
        if (session is null) return OperationResult.Fail("Không tìm thấy ca thi.");

        session.IsScoreLocked = isLocked;
        session.LockedAt = isLocked ? DateTime.Now : null;
        session.LockedByUserId = isLocked ? actorUserId : null;
        uow.ExamSessions.Update(session);
        await uow.SaveChangesAsync(ct);

        return OperationResult.Ok(isLocked ? "Đã khóa bảng điểm ca thi." : "Đã mở khóa bảng điểm ca thi.");
    }

    public async Task<List<ScoreAuditLogDto>> GetSessionAuditLogsAsync(int sessionId, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var logs = await uow.ScoreAuditLogs.GetBySessionAsync(sessionId, ct);
        return logs.Select(MapAudit).ToList();
    }

    public async Task<List<ScoreAuditLogDto>> GetRegistrationAuditLogsAsync(int registrationId, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var logs = await uow.ScoreAuditLogs.GetByRegistrationAsync(registrationId, ct);
        return logs.Select(MapAudit).ToList();
    }

    public async Task<List<StudentResultDto>> GetStudentResultsAsync(int studentId, int? periodId = null, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var regs = await uow.ExamRegistrations.GetByStudentWithDetailsAsync(studentId, periodId, ct);
        return regs.Select(r =>
        {
            var s = r.ExamSession!;
            return new StudentResultDto
            {
                ExamRegistrationId = r.Id,
                PeriodName = s.ExamPeriod?.PeriodName ?? string.Empty,
                AcademicYear = s.ExamPeriod?.AcademicYear ?? string.Empty,
                Semester = s.ExamPeriod?.Semester ?? string.Empty,
                SessionCode = s.SessionCode,
                SubjectCode = s.Subject?.SubjectCode ?? string.Empty,
                SubjectName = s.Subject?.SubjectName ?? string.Empty,
                Credits = s.Subject?.Credits ?? 0,
                ExamDate = s.ExamDate,
                SeatNumber = r.SeatNumber,
                AttendanceStatus = r.AttendanceStatus,
                Score = r.Score,
                PassScore = s.Subject?.PassScore ?? 5.0m,
                IsScoreLocked = s.IsScoreLocked,
                Note = r.Note
            };
        }).ToList();
    }

    private static ScoreAuditLogDto MapAudit(ScoreAuditLog l) => new()
    {
        Id = l.Id,
        ExamRegistrationId = l.ExamRegistrationId,
        SessionCode = l.ExamRegistration?.ExamSession?.SessionCode ?? string.Empty,
        SubjectName = l.ExamRegistration?.ExamSession?.Subject?.SubjectName ?? string.Empty,
        StudentCode = l.ExamRegistration?.Student?.StudentCode ?? string.Empty,
        StudentName = l.ExamRegistration?.Student?.FullName ?? string.Empty,
        OldScore = l.OldScore,
        NewScore = l.NewScore,
        OldStatus = l.OldStatus,
        NewStatus = l.NewStatus,
        Reason = l.Reason,
        ChangedByName = l.ChangedByUser?.FullName ?? "Hệ thống",
        ChangedAt = l.ChangedAt
    };
}

public class StatisticsService : IStatisticsService
{
    private readonly IUnitOfWorkFactory _uowFactory;

    public StatisticsService(IUnitOfWorkFactory uowFactory)
    {
        _uowFactory = uowFactory;
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(ReportFilterDto? filter = null, CancellationToken ct = default)
    {
        filter ??= new ReportFilterDto();
        await using var uow = _uowFactory.Create();

        var summary = new DashboardSummaryDto
        {
            TotalStudents = await uow.Students.CountAsync(null, ct),
            TotalLecturers = await uow.Lecturers.CountAsync(null, ct),
            TotalSubjects = await uow.Subjects.CountAsync(null, ct),
            TotalRooms = await uow.ExamRooms.CountAsync(r => r.IsActive, ct),
            TotalQuestions = await uow.Questions.CountAsync(q => q.IsActive, ct),
            TotalExamPapers = await uow.ExamPapers.CountAsync(null, ct)
        };

        var sessions = await uow.ExamSessions.GetAllWithDetailsAsync(filter.ExamPeriodId, filter.SubjectId, ct);
        summary.TotalExamSessions = sessions.Count;
        summary.UpcomingSessionsCount = sessions.Count(s => s.ExamDate.Date >= DateTime.Today);

        var registrations = await uow.ExamRegistrations.GetAllForStatisticsAsync(filter.ExamPeriodId, filter.SubjectId, filter.ClassId, ct);
        var graded = registrations
            .Where(r => r.Score.HasValue || r.AttendanceStatus is AttendanceStatus.Absent or AttendanceStatus.Suspended)
            .ToList();

        summary.TotalGradedEntries = graded.Count;
        summary.TotalAbsentOrSuspended = graded.Count(r => r.AttendanceStatus is AttendanceStatus.Absent or AttendanceStatus.Suspended);
        summary.TotalPassedEntries = graded.Count(r => ScoreClassificationHelper.IsPassed(r.Score, r.AttendanceStatus, r.ExamSession?.Subject?.PassScore ?? 5.0m));
        summary.TotalFailedEntries = summary.TotalGradedEntries - summary.TotalPassedEntries;

        var numericScores = graded.Where(r => r.Score.HasValue).Select(r => r.Score!.Value).ToList();
        summary.OverallAverageScore = numericScores.Count == 0 ? 0 : Math.Round(numericScores.Average(), 2);

        // Phổ điểm 5 nhóm
        summary.ScoreDistribution = new List<ScoreDistributionBucketDto>
        {
            new() { RangeLabel = "0 - <4 (Kém)", Count = numericScores.Count(x => x < 4.0m) },
            new() { RangeLabel = "4 - <5 (Yếu)", Count = numericScores.Count(x => x >= 4.0m && x < 5.0m) },
            new() { RangeLabel = "5 - <6.5 (TB)", Count = numericScores.Count(x => x >= 5.0m && x < 6.5m) },
            new() { RangeLabel = "6.5 - <8 (Khá)", Count = numericScores.Count(x => x >= 6.5m && x < 8.0m) },
            new() { RangeLabel = "8 - <9 (Giỏi)", Count = numericScores.Count(x => x >= 8.0m && x < 9.0m) },
            new() { RangeLabel = "9 - 10 (Xuất sắc)", Count = numericScores.Count(x => x >= 9.0m) }
        };

        // Tỷ lệ Đậu/Rớt theo môn học
        summary.SubjectPassRates = registrations
            .GroupBy(r => r.ExamSession!.Subject!)
            .Select(g =>
            {
                var sub = g.Key;
                var subGraded = g.Where(r => r.Score.HasValue || r.AttendanceStatus is AttendanceStatus.Absent or AttendanceStatus.Suspended).ToList();
                var passed = subGraded.Count(r => ScoreClassificationHelper.IsPassed(r.Score, r.AttendanceStatus, sub.PassScore));
                var scores = subGraded.Where(r => r.Score.HasValue).Select(r => r.Score!.Value).ToList();
                return new SubjectPassRateDto
                {
                    SubjectId = sub.Id,
                    SubjectCode = sub.SubjectCode,
                    SubjectName = sub.SubjectName,
                    TotalStudents = g.Count(),
                    GradedCount = subGraded.Count,
                    PassedCount = passed,
                    FailedCount = subGraded.Count - passed,
                    AbsentOrSuspendedCount = subGraded.Count(r => r.AttendanceStatus is AttendanceStatus.Absent or AttendanceStatus.Suspended),
                    AverageScore = scores.Count == 0 ? 0 : Math.Round(scores.Average(), 2)
                };
            })
            .OrderBy(x => x.SubjectCode)
            .ToList();

        // Thống kê khối lượng coi thi của giám thị
        var lecturers = await uow.Lecturers.Query().AsNoTracking().OrderBy(l => l.LecturerCode).ToListAsync(ct);
        summary.ProctorWorkloads = lecturers.Select(l => new ProctorWorkloadDto
        {
            LecturerId = l.Id,
            LecturerCode = l.LecturerCode,
            FullName = l.FullName,
            Department = l.Department,
            Proctor1Count = sessions.Count(s => s.Proctor1Id == l.Id),
            Proctor2Count = sessions.Count(s => s.Proctor2Id == l.Id)
        }).OrderByDescending(x => x.TotalSessions).ThenBy(x => x.LecturerCode).ToList();

        return summary;
    }
}
