using ExamManagement.BLL.Services;
using ExamManagement.DAL.Context;
using ExamManagement.DAL.Interfaces;
using ExamManagement.DAL.Seed;
using ExamManagement.DAL.UnitOfWork;
using ExamManagement.Models.DTOs;
using ExamManagement.Models.Enums;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ExamManagement.Tests;

internal sealed class SqliteTestDbContextFactory : IDbContextFactory<ExamDbContext>
{
    private readonly DbContextOptions<ExamDbContext> _options;

    public SqliteTestDbContextFactory(SqliteConnection connection)
    {
        _options = new DbContextOptionsBuilder<ExamDbContext>()
            .UseSqlite(connection)
            .Options;
    }

    public ExamDbContext CreateDbContext() => new(_options);
}

public sealed class TestFixture : IAsyncLifetime
{
    public SqliteConnection Connection { get; private set; } = null!;
    public IUnitOfWorkFactory UowFactory { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        Connection = new SqliteConnection("DataSource=:memory:");
        await Connection.OpenAsync();
        var ctxFactory = new SqliteTestDbContextFactory(Connection);
        UowFactory = new UnitOfWorkFactory(ctxFactory);

        await using var ctx = ctxFactory.CreateDbContext();
        await DbInitializer.InitializeAsync(ctx, useEnsureCreatedFallback: true);
    }

    public async Task DisposeAsync()
    {
        await Connection.DisposeAsync();
    }
}

public class ExamSystemTests
{
    [Fact]
    public async Task Auth_SeedAccountsLoginAndPasswordChange_Works()
    {
        var fx = new TestFixture();
        await fx.InitializeAsync();
        try
        {
            var auth = new AuthService(fx.UowFactory);

            var adminLogin = await auth.LoginAsync(new LoginRequest { Username = "admin", Password = "Admin@123" });
            Assert.True(adminLogin.Success);
            Assert.Equal(UserRole.Admin, adminLogin.Data!.Role);

            var gvLogin = await auth.LoginAsync(new LoginRequest { Username = "gv001", Password = "Gv@123456" });
            Assert.True(gvLogin.Success);
            Assert.Equal(UserRole.Lecturer, gvLogin.Data!.Role);
            Assert.NotNull(gvLogin.Data.LecturerId);

            var svLogin = await auth.LoginAsync(new LoginRequest { Username = "sv001", Password = "Sv@123456" });
            Assert.True(svLogin.Success);
            Assert.Equal(UserRole.Student, svLogin.Data!.Role);
            Assert.NotNull(svLogin.Data.StudentId);

            var wrong = await auth.LoginAsync(new LoginRequest { Username = "admin", Password = "WrongPassword" });
            Assert.False(wrong.Success);

            var change = await auth.ChangePasswordAsync(new ChangePasswordRequest
            {
                UserId = svLogin.Data.UserId,
                CurrentPassword = "Sv@123456",
                NewPassword = "NewPass@123",
                ConfirmPassword = "NewPass@123"
            });
            Assert.True(change.Success);

            var loginAfterChange = await auth.LoginAsync(new LoginRequest { Username = "sv001", Password = "NewPass@123" });
            Assert.True(loginAfterChange.Success);
        }
        finally
        {
            await fx.DisposeAsync();
        }
    }

    [Fact]
    public async Task Scheduling_DetectsRoomProctorStudentAndCapacityConflicts()
    {
        var fx = new TestFixture();
        await fx.InitializeAsync();
        try
        {
            var scheduling = new ExamSchedulingService(fx.UowFactory);
            var catalog = new CatalogService(fx.UowFactory);

            var periods = await scheduling.GetPeriodsAsync();
            var subjects = await catalog.GetSubjectsAsync();
            var rooms = await catalog.GetRoomsAsync();
            var lecturers = await catalog.GetLecturersAsync();
            var existingSessions = await scheduling.GetSessionsAsync();

            var targetSession = existingSessions.First(s => s.SessionCode == "CA-NW202-01");

            // 1. Trùng phòng thi & Trùng giám thị cùng ngày và giao khung giờ (08:00 - 09:30 giao với 07:30 - 09:00)
            var conflictCheck = await scheduling.CheckSessionConflictsAsync(new SaveExamSessionRequest
            {
                SessionCode = "CA-TEST-CONFLICT",
                ExamPeriodId = targetSession.ExamPeriodId,
                SubjectId = subjects[1].Id,
                ExamRoomId = targetSession.ExamRoomId, // trùng phòng
                ExamDate = targetSession.ExamDate,
                StartTime = new TimeSpan(8, 0, 0),
                EndTime = new TimeSpan(9, 30, 0),
                Proctor1Id = targetSession.Proctor1Id, // trùng giám thị 1
                Proctor2Id = targetSession.Proctor1Id  // trùng giám thị 1 == 2
            });

            Assert.True(conflictCheck.HasConflicts);
            Assert.Contains(conflictCheck.Conflicts, c => c.ConflictType == "Room");
            Assert.Contains(conflictCheck.Conflicts, c => c.ConflictType == "Proctor");

            // 2. Tạo ca thi hợp lệ ở phòng khác, giám thị khác nhưng CÙNG KHUNG GIỜ với CA-NW202-01 -> kiểm tra trùng lịch Sinh viên!
            var otherRoom = rooms.First(r => r.Id != targetSession.ExamRoomId);
            var freeProctor = lecturers.First(l => l.Id != targetSession.Proctor1Id && l.Id != targetSession.Proctor2Id);
            var saveOk = await scheduling.SaveSessionAsync(new SaveExamSessionRequest
            {
                SessionCode = "CA-TEST-OK",
                ExamPeriodId = targetSession.ExamPeriodId,
                SubjectId = subjects[1].Id,
                ExamRoomId = otherRoom.Id,
                ExamDate = targetSession.ExamDate,
                StartTime = targetSession.StartTime,
                EndTime = targetSession.EndTime,
                Proctor1Id = freeProctor.Id
            });
            Assert.True(saveOk.Success);

            // Thử phân bổ lớp CNTT-K20A (đã thi CA-NW202-01 cùng giờ) -> phải bị chặn trùng giờ toàn bộ!
            var classes = await catalog.GetClassesAsync();
            var k20a = classes.First(c => c.ClassCode == "CNTT-K20A");
            var assignOverlap = await scheduling.AutoAssignStudentsAsync(new AutoAssignStudentsRequest
            {
                ExamSessionId = saveOk.Data,
                ClassId = k20a.Id,
                SeatPrefix = "SBD"
            });
            Assert.True(assignOverlap.Success);
            Assert.Equal(0, assignOverlap.Data!.AssignedCount);
            Assert.Equal(5, assignOverlap.Data.SkippedReasons.Count);

            // Kiểm tra giới hạn sức chứa phòng (tạo phòng sức chứa 2 -> chỉ gán tối đa 2 SV)
            var tinyRoomRes = await catalog.SaveRoomAsync(new ExamRoomDto
            {
                RoomCode = "TINY01",
                RoomName = "Phòng nhỏ test",
                Building = "Test",
                Capacity = 2,
                IsActive = true
            });
            Assert.True(tinyRoomRes.Success);

            var nw202 = subjects.First(s => s.SubjectCode == "NW202");
            var tinySession = await scheduling.SaveSessionAsync(new SaveExamSessionRequest
            {
                SessionCode = "CA-TINY-01",
                ExamPeriodId = targetSession.ExamPeriodId,
                SubjectId = nw202.Id,
                ExamRoomId = tinyRoomRes.Data,
                ExamDate = DateTime.Today.AddDays(12),
                StartTime = new TimeSpan(14, 0, 0),
                EndTime = new TimeSpan(15, 30, 0),
                Proctor1Id = freeProctor.Id
            });
            Assert.True(tinySession.Success);

            var k19a = classes.First(c => c.ClassCode == "KTPM-K19A");
            var assignTiny = await scheduling.AutoAssignStudentsAsync(new AutoAssignStudentsRequest
            {
                ExamSessionId = tinySession.Data,
                ClassId = k19a.Id,
                SeatPrefix = "SBD"
            });
            Assert.True(assignTiny.Success);
            Assert.Equal(2, assignTiny.Data!.AssignedCount);
            Assert.Equal(3, assignTiny.Data.SkippedReasons.Count);
            Assert.All(assignTiny.Data.SkippedReasons, r => Assert.Contains("đã đầy", r));
        }
        finally
        {
            await fx.DisposeAsync();
        }
    }

    [Fact]
    public async Task ExamPaper_AutoGenerateMatrixAndShuffleVariants_MapsCorrectAnswers()
    {
        var fx = new TestFixture();
        await fx.InitializeAsync();
        try
        {
            var paperSvc = new ExamPaperService(fx.UowFactory);
            var catalog = new CatalogService(fx.UowFactory);
            var cs101 = (await catalog.GetSubjectsAsync()).First(s => s.SubjectCode == "CS101");

            var generated = await paperSvc.AutoGenerateQuestionsAsync(new AutoGeneratePaperRequest
            {
                SubjectId = cs101.Id,
                EasyCount = 2,
                MediumCount = 2,
                HardCount = 2,
                TargetTotalScore = 10.0m
            });
            Assert.True(generated.Success);
            Assert.Equal(6, generated.Data!.Count);
            Assert.Equal(10.0m, generated.Data.Sum(q => q.Point));

            var saved = await paperSvc.SaveAsync(new SaveExamPaperRequest
            {
                PaperCode = "CS101-AUTO",
                Title = "Đề thi tự động ma trận",
                SubjectId = cs101.Id,
                DurationMinutes = 60,
                AcademicYear = "2026-2027",
                Semester = "Học kỳ 1",
                Status = ExamPaperStatus.Approved,
                Questions = generated.Data.Select((q, i) => new ExamPaperQuestionSelectionDto
                {
                    QuestionId = q.QuestionId,
                    OrderIndex = i + 1,
                    Point = q.Point
                }).ToList()
            });
            Assert.True(saved.Success);

            var shuffled = await paperSvc.ShuffleAndCreateVariantsAsync(new ShufflePaperRequest
            {
                SourcePaperId = saved.Data,
                VariantCount = 3,
                ShuffleQuestions = true,
                ShuffleOptions = true
            });
            Assert.True(shuffled.Success);
            Assert.Equal(3, shuffled.Data!.Count);

            // Kiểm tra ánh xạ đáp án đúng sau khi trộn A/B/C/D vẫn trỏ đúng nội dung gốc
            var variantDetail = await paperSvc.GetDetailAsync(shuffled.Data[0].Id);
            Assert.NotNull(variantDetail);
            foreach (var q in variantDetail!.Questions.Where(x => x.QuestionType == QuestionType.MultipleChoice))
            {
                var (opts, mappedCorrect) = q.GetRenderedOptions();
                Assert.Equal(4, opts.Count);
                var originalCorrectText = q.CorrectOption switch
                {
                    "A" => q.OptionA,
                    "B" => q.OptionB,
                    "C" => q.OptionC,
                    "D" => q.OptionD,
                    _ => null
                };
                var renderedCorrectText = opts.First(o => o.Label == mappedCorrect).Text;
                Assert.Equal(originalCorrectText, renderedCorrectText);
            }
        }
        finally
        {
            await fx.DisposeAsync();
        }
    }

    [Fact]
    public async Task Grading_EnforcesReasonOnEdit_LockUnlock_AndExportsAllFormats()
    {
        var fx = new TestFixture();
        await fx.InitializeAsync();
        var tempDir = Path.Combine(Path.GetTempPath(), "ExamMgmtTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        try
        {
            var auth = new AuthService(fx.UowFactory);
            var scheduling = new ExamSchedulingService(fx.UowFactory);
            var grading = new GradingService(fx.UowFactory);
            var stats = new StatisticsService(fx.UowFactory);
            var papers = new ExamPaperService(fx.UowFactory);
            var export = new ExportService(scheduling, grading, stats, papers);

            var gv = (await auth.LoginAsync(new LoginRequest { Username = "gv001", Password = "Gv@123456" })).Data!;
            var giaovu = (await auth.LoginAsync(new LoginRequest { Username = "giaovu", Password = "Giaovu@123" })).Data!;

            var sessions = await scheduling.GetSessionsAsync();
            var openSession = sessions.First(s => s.SessionCode == "CA-CS101-02");
            var entries = await grading.GetGradeEntriesAsync(openSession.Id);

            // 1. Sửa điểm cũ mà KHÔNG nhập lý do -> phải bị từ chối
            var first = entries[0];
            var failNoReason = await grading.SaveGradesAsync(new SaveGradesRequest
            {
                ExamSessionId = openSession.Id,
                ChangedByUserId = gv.UserId,
                ChangeReason = "",
                Items = new List<UpdateGradeItemDto>
                {
                    new() { ExamRegistrationId = first.ExamRegistrationId, AttendanceStatus = AttendanceStatus.Attended, Score = 9.00m }
                }
            });
            Assert.False(failNoReason.Success);

            // 2. Sửa điểm cũ CÓ lý do -> thành công & ghi AuditLog
            var okWithReason = await grading.SaveGradesAsync(new SaveGradesRequest
            {
                ExamSessionId = openSession.Id,
                ChangedByUserId = gv.UserId,
                ChangeReason = "Cập nhật sau chấm phúc khảo",
                Items = new List<UpdateGradeItemDto>
                {
                    new() { ExamRegistrationId = first.ExamRegistrationId, AttendanceStatus = AttendanceStatus.Attended, Score = 9.00m }
                }
            });
            Assert.True(okWithReason.Success);

            var logs = await grading.GetSessionAuditLogsAsync(openSession.Id);
            Assert.Single(logs);
            Assert.Equal(9.00m, logs[0].NewScore);

            // 3. Khóa điểm -> chặn lưu; Giảng viên không được mở khóa; Giáo vụ mở khóa được
            var lockRes = await grading.SetScoreLockAsync(openSession.Id, true, gv.UserId, gv.Role);
            Assert.True(lockRes.Success);

            var blockedEdit = await grading.SaveGradesAsync(new SaveGradesRequest
            {
                ExamSessionId = openSession.Id,
                ChangedByUserId = gv.UserId,
                ChangeReason = "Thử sửa khi đã khóa",
                Items = new List<UpdateGradeItemDto>
                {
                    new() { ExamRegistrationId = first.ExamRegistrationId, AttendanceStatus = AttendanceStatus.Attended, Score = 9.50m }
                }
            });
            Assert.False(blockedEdit.Success);

            var lecturerUnlock = await grading.SetScoreLockAsync(openSession.Id, false, gv.UserId, gv.Role);
            Assert.False(lecturerUnlock.Success);

            var academicUnlock = await grading.SetScoreLockAsync(openSession.Id, false, giaovu.UserId, giaovu.Role);
            Assert.True(academicUnlock.Success);

            // 4. Thống kê & Xuất toàn bộ file Excel, Word, PDF
            var dashboard = await stats.GetDashboardSummaryAsync();
            Assert.True(dashboard.TotalStudents >= 15);
            Assert.True(dashboard.TotalGradedEntries > 0);
            Assert.NotEmpty(dashboard.ScoreDistribution);
            Assert.NotEmpty(dashboard.SubjectPassRates);

            var rosterXlsx = Path.Combine(tempDir, "roster.xlsx");
            var gradesXlsx = Path.Combine(tempDir, "grades.xlsx");
            var statsXlsx = Path.Combine(tempDir, "stats.xlsx");
            var paperDocx = Path.Combine(tempDir, "paper.docx");
            var paperPdf = Path.Combine(tempDir, "paper.pdf");

            var allPapers = await papers.GetAllAsync();
            var paperId = allPapers.First().Id;

            Assert.True((await export.ExportRoomRosterToExcelAsync(openSession.Id, rosterXlsx)).Success);
            Assert.True((await export.ExportGradesToExcelAsync(openSession.Id, gradesXlsx)).Success);
            Assert.True((await export.ExportStatisticsToExcelAsync(new ReportFilterDto(), statsXlsx)).Success);
            Assert.True((await export.ExportExamPaperToDocxAsync(paperId, paperDocx, includeAnswerKey: true)).Success);
            Assert.True((await export.ExportExamPaperToPdfAsync(paperId, paperPdf, includeAnswerKey: true)).Success);

            Assert.True(new FileInfo(rosterXlsx).Length > 1000);
            Assert.True(new FileInfo(gradesXlsx).Length > 1000);
            Assert.True(new FileInfo(statsXlsx).Length > 1000);
            Assert.True(new FileInfo(paperDocx).Length > 1000);
            Assert.True(new FileInfo(paperPdf).Length > 1000);
        }
        finally
        {
            await fx.DisposeAsync();
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true);
        }
    }
}
