using ExamManagement.Models.DTOs;
using ExamManagement.Models.Enums;

namespace ExamManagement.BLL.Interfaces;

public interface IDatabaseService
{
    Task<OperationResult> TestConnectionAsync(string connectionString, CancellationToken ct = default);
    Task<OperationResult> InitializeAndSeedAsync(CancellationToken ct = default);
    DatabaseConfigDto ParseConnectionString(string connectionString);
}

public interface IAuthService
{
    Task<OperationResult<CurrentUserSession>> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<OperationResult> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default);
}

public interface IUserService
{
    Task<List<UserDto>> GetAllAsync(UserRole? role = null, string? keyword = null, CancellationToken ct = default);
    Task<OperationResult<int>> SaveAsync(SaveUserRequest request, CancellationToken ct = default);
    Task<OperationResult> ResetPasswordAsync(int userId, string newPassword, CancellationToken ct = default);
    Task<OperationResult> ToggleActiveAsync(int userId, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(int userId, int currentUserId, CancellationToken ct = default);
}

public interface ICatalogService
{
    Task<List<StudentClassDto>> GetClassesAsync(string? keyword = null, CancellationToken ct = default);
    Task<OperationResult<int>> SaveClassAsync(StudentClassDto dto, CancellationToken ct = default);
    Task<OperationResult> DeleteClassAsync(int id, CancellationToken ct = default);

    Task<List<StudentDto>> GetStudentsAsync(int? classId = null, string? keyword = null, CancellationToken ct = default);
    Task<OperationResult<int>> SaveStudentAsync(StudentDto dto, bool autoCreateAccount = true, CancellationToken ct = default);
    Task<OperationResult> DeleteStudentAsync(int id, CancellationToken ct = default);

    Task<List<LecturerDto>> GetLecturersAsync(string? keyword = null, CancellationToken ct = default);
    Task<OperationResult<int>> SaveLecturerAsync(LecturerDto dto, bool autoCreateAccount = true, CancellationToken ct = default);
    Task<OperationResult> DeleteLecturerAsync(int id, CancellationToken ct = default);

    Task<List<SubjectDto>> GetSubjectsAsync(string? keyword = null, CancellationToken ct = default);
    Task<OperationResult<int>> SaveSubjectAsync(SubjectDto dto, CancellationToken ct = default);
    Task<OperationResult> DeleteSubjectAsync(int id, CancellationToken ct = default);

    Task<List<ChapterDto>> GetChaptersBySubjectAsync(int subjectId, CancellationToken ct = default);
    Task<OperationResult<int>> SaveChapterAsync(ChapterDto dto, CancellationToken ct = default);
    Task<OperationResult> DeleteChapterAsync(int id, CancellationToken ct = default);

    Task<List<ExamRoomDto>> GetRoomsAsync(bool onlyActive = false, string? keyword = null, CancellationToken ct = default);
    Task<OperationResult<int>> SaveRoomAsync(ExamRoomDto dto, CancellationToken ct = default);
    Task<OperationResult> DeleteRoomAsync(int id, CancellationToken ct = default);
}

public interface IQuestionService
{
    Task<List<QuestionDto>> SearchAsync(QuestionFilterDto filter, CancellationToken ct = default);
    Task<QuestionDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<OperationResult<int>> SaveAsync(QuestionDto dto, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default);
}

public interface IExamPaperService
{
    Task<List<ExamPaperDto>> GetAllAsync(int? subjectId = null, CancellationToken ct = default);
    Task<ExamPaperDetailDto?> GetDetailAsync(int id, CancellationToken ct = default);
    Task<OperationResult<int>> SaveAsync(SaveExamPaperRequest request, CancellationToken ct = default);
    Task<OperationResult> UpdateStatusAsync(int paperId, ExamPaperStatus status, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default);
    Task<OperationResult<List<ExamPaperQuestionItemDto>>> AutoGenerateQuestionsAsync(AutoGeneratePaperRequest request, CancellationToken ct = default);
    Task<OperationResult<List<ExamPaperDto>>> ShuffleAndCreateVariantsAsync(ShufflePaperRequest request, CancellationToken ct = default);
}

public interface IExamSchedulingService
{
    Task<List<ExamPeriodDto>> GetPeriodsAsync(CancellationToken ct = default);
    Task<OperationResult<int>> SavePeriodAsync(ExamPeriodDto dto, CancellationToken ct = default);
    Task<OperationResult> DeletePeriodAsync(int id, CancellationToken ct = default);

    Task<List<ExamSessionDto>> GetSessionsAsync(int? periodId = null, int? subjectId = null, CancellationToken ct = default);
    Task<ExamSessionDto?> GetSessionByIdAsync(int sessionId, CancellationToken ct = default);
    Task<ScheduleConflictResult> CheckSessionConflictsAsync(SaveExamSessionRequest request, CancellationToken ct = default);
    Task<OperationResult<int>> SaveSessionAsync(SaveExamSessionRequest request, CancellationToken ct = default);
    Task<OperationResult> DeleteSessionAsync(int id, CancellationToken ct = default);

    Task<List<ExamRegistrationDto>> GetSessionRegistrationsAsync(int sessionId, CancellationToken ct = default);
    Task<OperationResult<AutoAssignStudentsResult>> AutoAssignStudentsAsync(AutoAssignStudentsRequest request, CancellationToken ct = default);
    Task<OperationResult> RemoveRegistrationAsync(int registrationId, CancellationToken ct = default);

    Task<List<ProctorScheduleDto>> GetProctorScheduleAsync(int lecturerId, int? periodId = null, CancellationToken ct = default);
    Task<List<StudentScheduleDto>> GetStudentScheduleAsync(int studentId, int? periodId = null, CancellationToken ct = default);
}

public interface IGradingService
{
    Task<List<GradeEntryDto>> GetGradeEntriesAsync(int sessionId, CancellationToken ct = default);
    Task<OperationResult> SaveGradesAsync(SaveGradesRequest request, CancellationToken ct = default);
    Task<OperationResult> SetScoreLockAsync(int sessionId, bool isLocked, int actorUserId, UserRole actorRole, CancellationToken ct = default);
    Task<List<ScoreAuditLogDto>> GetSessionAuditLogsAsync(int sessionId, CancellationToken ct = default);
    Task<List<ScoreAuditLogDto>> GetRegistrationAuditLogsAsync(int registrationId, CancellationToken ct = default);
    Task<List<StudentResultDto>> GetStudentResultsAsync(int studentId, int? periodId = null, CancellationToken ct = default);
}

public interface IStatisticsService
{
    Task<DashboardSummaryDto> GetDashboardSummaryAsync(ReportFilterDto? filter = null, CancellationToken ct = default);
}

public interface IExportService
{
    Task<OperationResult> ExportRoomRosterToExcelAsync(int sessionId, string filePath, CancellationToken ct = default);
    Task<OperationResult> ExportGradesToExcelAsync(int sessionId, string filePath, CancellationToken ct = default);
    Task<OperationResult> ExportStatisticsToExcelAsync(ReportFilterDto filter, string filePath, CancellationToken ct = default);
    Task<OperationResult> ExportExamPaperToDocxAsync(int paperId, string filePath, bool includeAnswerKey, CancellationToken ct = default);
    Task<OperationResult> ExportExamPaperToPdfAsync(int paperId, string filePath, bool includeAnswerKey, CancellationToken ct = default);
}
