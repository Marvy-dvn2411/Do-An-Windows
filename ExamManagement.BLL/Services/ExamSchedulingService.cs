using ExamManagement.BLL.Interfaces;
using ExamManagement.DAL.Interfaces;
using ExamManagement.Models.DTOs;
using ExamManagement.Models.Entities;
using ExamManagement.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ExamManagement.BLL.Services;

public class ExamSchedulingService : IExamSchedulingService
{
    private readonly IUnitOfWorkFactory _uowFactory;

    public ExamSchedulingService(IUnitOfWorkFactory uowFactory)
    {
        _uowFactory = uowFactory;
    }

    // ==================== EXAM PERIODS ====================
    public async Task<List<ExamPeriodDto>> GetPeriodsAsync(CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var list = await uow.ExamPeriods.Query()
            .AsNoTracking()
            .Include(p => p.ExamSessions)
            .OrderByDescending(p => p.StartDate)
            .ToListAsync(ct);

        return list.Select(p => new ExamPeriodDto
        {
            Id = p.Id,
            PeriodCode = p.PeriodCode,
            PeriodName = p.PeriodName,
            AcademicYear = p.AcademicYear,
            Semester = p.Semester,
            StartDate = p.StartDate,
            EndDate = p.EndDate,
            IsActive = p.IsActive,
            SessionCount = p.ExamSessions.Count
        }).ToList();
    }

    public async Task<OperationResult<int>> SavePeriodAsync(ExamPeriodDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.PeriodCode) || string.IsNullOrWhiteSpace(dto.PeriodName))
        {
            return OperationResult<int>.Fail("Mã kỳ thi và Tên kỳ thi không được để trống.");
        }
        if (dto.EndDate.Date < dto.StartDate.Date)
        {
            return OperationResult<int>.Fail("Ngày kết thúc kỳ thi phải lớn hơn hoặc bằng ngày bắt đầu.");
        }

        var code = dto.PeriodCode.Trim().ToUpperInvariant();
        await using var uow = _uowFactory.Create();
        if (await uow.ExamPeriods.AnyAsync(p => p.PeriodCode == code && p.Id != dto.Id, ct))
        {
            return OperationResult<int>.Fail($"Mã kỳ thi '{code}' đã tồn tại.");
        }

        if (dto.Id == 0)
        {
            var entity = new ExamPeriod
            {
                PeriodCode = code,
                PeriodName = dto.PeriodName.Trim(),
                AcademicYear = dto.AcademicYear.Trim(),
                Semester = dto.Semester.Trim(),
                StartDate = dto.StartDate.Date,
                EndDate = dto.EndDate.Date,
                IsActive = dto.IsActive
            };
            await uow.ExamPeriods.AddAsync(entity, ct);
            await uow.SaveChangesAsync(ct);
            return OperationResult<int>.Ok(entity.Id, "Thêm kỳ thi thành công.");
        }
        else
        {
            var entity = await uow.ExamPeriods.GetByIdAsync(dto.Id, ct);
            if (entity is null) return OperationResult<int>.Fail("Không tìm thấy kỳ thi.");

            entity.PeriodCode = code;
            entity.PeriodName = dto.PeriodName.Trim();
            entity.AcademicYear = dto.AcademicYear.Trim();
            entity.Semester = dto.Semester.Trim();
            entity.StartDate = dto.StartDate.Date;
            entity.EndDate = dto.EndDate.Date;
            entity.IsActive = dto.IsActive;
            uow.ExamPeriods.Update(entity);
            await uow.SaveChangesAsync(ct);
            return OperationResult<int>.Ok(entity.Id, "Cập nhật kỳ thi thành công.");
        }
    }

    public async Task<OperationResult> DeletePeriodAsync(int id, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var entity = await uow.ExamPeriods.GetByIdAsync(id, ct);
        if (entity is null) return OperationResult.Fail("Không tìm thấy kỳ thi.");

        if (await uow.ExamSessions.AnyAsync(s => s.ExamPeriodId == id, ct))
        {
            return OperationResult.Fail("Không thể xóa kỳ thi đang có ca thi.");
        }

        uow.ExamPeriods.Remove(entity);
        await uow.SaveChangesAsync(ct);
        return OperationResult.Ok("Đã xóa kỳ thi.");
    }

    // ==================== EXAM SESSIONS & CONFLICT CHECK ====================
    public async Task<List<ExamSessionDto>> GetSessionsAsync(int? periodId = null, int? subjectId = null, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var list = await uow.ExamSessions.GetAllWithDetailsAsync(periodId, subjectId, ct);
        return list.Select(MapSession).ToList();
    }

    public async Task<ExamSessionDto?> GetSessionByIdAsync(int sessionId, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var s = await uow.ExamSessions.GetDetailAsync(sessionId, ct);
        return s is null ? null : MapSession(s);
    }

    public async Task<ScheduleConflictResult> CheckSessionConflictsAsync(SaveExamSessionRequest request, CancellationToken ct = default)
    {
        var result = new ScheduleConflictResult();

        if (request.EndTime <= request.StartTime)
        {
            result.Conflicts.Add(new ConflictItem
            {
                ConflictType = "Time",
                Message = "Giờ kết thúc phải lớn hơn giờ bắt đầu."
            });
            return result;
        }

        if (request.Proctor2Id.HasValue && request.Proctor2Id.Value > 0 && request.Proctor2Id.Value == request.Proctor1Id)
        {
            result.Conflicts.Add(new ConflictItem
            {
                ConflictType = "Proctor",
                Message = "Giám thị 1 và Giám thị 2 không được là cùng một giảng viên."
            });
        }

        await using var uow = _uowFactory.Create();

        // Kiểm tra ngày thi nằm trong phạm vi kỳ thi
        var period = await uow.ExamPeriods.GetByIdAsync(request.ExamPeriodId, ct);
        if (period is not null && (request.ExamDate.Date < period.StartDate.Date || request.ExamDate.Date > period.EndDate.Date))
        {
            result.Conflicts.Add(new ConflictItem
            {
                ConflictType = "Time",
                Message = $"Ngày thi ({request.ExamDate:dd/MM/yyyy}) nằm ngoài thời gian của kỳ thi ({period.StartDate:dd/MM/yyyy} - {period.EndDate:dd/MM/yyyy})."
            });
        }

        var overlapping = await uow.ExamSessions.GetOverlappingSessionsAsync(
            request.ExamDate.Date,
            request.StartTime,
            request.EndTime,
            request.Id > 0 ? request.Id : null,
            ct);

        foreach (var other in overlapping)
        {
            var timeStr = $"{other.StartTime:hh\\:mm}-{other.EndTime:hh\\:mm}";
            if (other.ExamRoomId == request.ExamRoomId)
            {
                result.Conflicts.Add(new ConflictItem
                {
                    ConflictType = "Room",
                    Message = $"Trùng phòng thi {other.ExamRoom?.RoomCode}: Ca '{other.SessionCode}' ({other.Subject?.SubjectName}) đã sử dụng phòng này lúc {timeStr}."
                });
            }

            if (other.Proctor1Id == request.Proctor1Id || other.Proctor2Id == request.Proctor1Id)
            {
                var name = other.Proctor1Id == request.Proctor1Id ? other.Proctor1?.FullName : other.Proctor2?.FullName;
                result.Conflicts.Add(new ConflictItem
                {
                    ConflictType = "Proctor",
                    Message = $"Trùng lịch Giám thị 1 ({name}): Đã được phân công coi ca '{other.SessionCode}' tại phòng {other.ExamRoom?.RoomCode} lúc {timeStr}."
                });
            }

            if (request.Proctor2Id.HasValue && request.Proctor2Id.Value > 0 &&
                (other.Proctor1Id == request.Proctor2Id.Value || other.Proctor2Id == request.Proctor2Id.Value))
            {
                var name = other.Proctor1Id == request.Proctor2Id.Value ? other.Proctor1?.FullName : other.Proctor2?.FullName;
                result.Conflicts.Add(new ConflictItem
                {
                    ConflictType = "Proctor",
                    Message = $"Trùng lịch Giám thị 2 ({name}): Đã được phân công coi ca '{other.SessionCode}' tại phòng {other.ExamRoom?.RoomCode} lúc {timeStr}."
                });
            }
        }

        // Nếu đang cập nhật ca thi đã có sinh viên -> kiểm tra sức chứa phòng mới và trùng lịch SV
        if (request.Id > 0)
        {
            var existingRegs = await uow.ExamRegistrations.GetBySessionWithStudentsAsync(request.Id, ct);
            var room = await uow.ExamRooms.GetByIdAsync(request.ExamRoomId, ct);
            if (room is not null && existingRegs.Count > room.Capacity)
            {
                result.Conflicts.Add(new ConflictItem
                {
                    ConflictType = "Capacity",
                    Message = $"Phòng {room.RoomCode} chỉ có sức chứa {room.Capacity}, không đủ cho {existingRegs.Count} sinh viên đã xếp vào ca thi này."
                });
            }

            if (existingRegs.Count > 0)
            {
                var studentIds = existingRegs.Select(r => r.StudentId).ToList();
                var studentConflicts = await uow.ExamRegistrations.GetOverlappingStudentRegistrationsAsync(
                    studentIds,
                    request.ExamDate.Date,
                    request.StartTime,
                    request.EndTime,
                    request.Id,
                    ct);

                foreach (var sc in studentConflicts.Take(10))
                {
                    result.Conflicts.Add(new ConflictItem
                    {
                        ConflictType = "Student",
                        Message = $"Trùng lịch thí sinh {sc.Student?.StudentCode} ({sc.Student?.FullName}): Đang có ca '{sc.ExamSession?.SessionCode}' ({sc.ExamSession?.Subject?.SubjectName}) cùng khung giờ."
                    });
                }

                if (studentConflicts.Count > 10)
                {
                    result.Conflicts.Add(new ConflictItem
                    {
                        ConflictType = "Student",
                        Message = $"... và còn {studentConflicts.Count - 10} sinh viên khác bị trùng lịch."
                    });
                }
            }
        }

        return result;
    }

    public async Task<OperationResult<int>> SaveSessionAsync(SaveExamSessionRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.SessionCode))
        {
            return OperationResult<int>.Fail("Mã ca thi không được để trống.");
        }
        if (request.ExamPeriodId <= 0 || request.SubjectId <= 0 || request.ExamRoomId <= 0 || request.Proctor1Id <= 0)
        {
            return OperationResult<int>.Fail("Vui lòng chọn đầy đủ Kỳ thi, Môn học, Phòng thi và Giám thị 1.");
        }

        var conflictResult = await CheckSessionConflictsAsync(request, ct);
        if (conflictResult.HasConflicts)
        {
            var msgs = conflictResult.Conflicts.Select(c => $"• {c.Message}").ToList();
            return OperationResult<int>.Fail("Phát hiện xung đột lịch thi:\n" + string.Join("\n", msgs), msgs);
        }

        var code = request.SessionCode.Trim().ToUpperInvariant();
        await using var uow = _uowFactory.Create();
        if (await uow.ExamSessions.AnyAsync(s => s.SessionCode == code && s.Id != request.Id, ct))
        {
            return OperationResult<int>.Fail($"Mã ca thi '{code}' đã tồn tại.");
        }

        if (request.Id == 0)
        {
            var entity = new ExamSession
            {
                SessionCode = code,
                ExamPeriodId = request.ExamPeriodId,
                SubjectId = request.SubjectId,
                ExamRoomId = request.ExamRoomId,
                ExamPaperId = request.ExamPaperId > 0 ? request.ExamPaperId : null,
                ExamDate = request.ExamDate.Date,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                Proctor1Id = request.Proctor1Id,
                Proctor2Id = request.Proctor2Id > 0 ? request.Proctor2Id : null,
                Note = request.Note?.Trim()
            };
            await uow.ExamSessions.AddAsync(entity, ct);
            await uow.SaveChangesAsync(ct);
            return OperationResult<int>.Ok(entity.Id, $"Tạo ca thi '{code}' thành công.");
        }
        else
        {
            var entity = await uow.ExamSessions.GetByIdAsync(request.Id, ct);
            if (entity is null) return OperationResult<int>.Fail("Không tìm thấy ca thi.");

            entity.SessionCode = code;
            entity.ExamPeriodId = request.ExamPeriodId;
            entity.SubjectId = request.SubjectId;
            entity.ExamRoomId = request.ExamRoomId;
            entity.ExamPaperId = request.ExamPaperId > 0 ? request.ExamPaperId : null;
            entity.ExamDate = request.ExamDate.Date;
            entity.StartTime = request.StartTime;
            entity.EndTime = request.EndTime;
            entity.Proctor1Id = request.Proctor1Id;
            entity.Proctor2Id = request.Proctor2Id > 0 ? request.Proctor2Id : null;
            entity.Note = request.Note?.Trim();

            uow.ExamSessions.Update(entity);
            await uow.SaveChangesAsync(ct);
            return OperationResult<int>.Ok(entity.Id, $"Cập nhật ca thi '{code}' thành công.");
        }
    }

    public async Task<OperationResult> DeleteSessionAsync(int id, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var entity = await uow.ExamSessions.GetByIdAsync(id, ct);
        if (entity is null) return OperationResult.Fail("Không tìm thấy ca thi.");

        if (entity.IsScoreLocked)
        {
            return OperationResult.Fail("Không thể xóa ca thi đã khóa bảng điểm.");
        }

        var regs = await uow.ExamRegistrations.FindAsync(r => r.ExamSessionId == id, ct);
        if (regs.Any(r => r.Score.HasValue))
        {
            return OperationResult.Fail("Không thể xóa ca thi đã nhập điểm cho thí sinh.");
        }

        if (regs.Count > 0)
        {
            uow.ExamRegistrations.RemoveRange(regs);
        }

        uow.ExamSessions.Remove(entity);
        await uow.SaveChangesAsync(ct);
        return OperationResult.Ok("Đã xóa ca thi.");
    }

    // ==================== STUDENT ASSIGNMENT & SBD ====================
    public async Task<List<ExamRegistrationDto>> GetSessionRegistrationsAsync(int sessionId, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var list = await uow.ExamRegistrations.GetBySessionWithStudentsAsync(sessionId, ct);
        return list.Select(r => new ExamRegistrationDto
        {
            Id = r.Id,
            ExamSessionId = r.ExamSessionId,
            StudentId = r.StudentId,
            StudentCode = r.Student?.StudentCode ?? string.Empty,
            StudentName = r.Student?.FullName ?? string.Empty,
            ClassCode = r.Student?.StudentClass?.ClassCode ?? string.Empty,
            DateOfBirth = r.Student?.DateOfBirth ?? DateTime.MinValue,
            SeatNumber = r.SeatNumber,
            AttendanceStatus = r.AttendanceStatus,
            Score = r.Score,
            Note = r.Note
        }).ToList();
    }

    public async Task<OperationResult<AutoAssignStudentsResult>> AutoAssignStudentsAsync(
        AutoAssignStudentsRequest request,
        CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var session = await uow.ExamSessions.GetDetailAsync(request.ExamSessionId, ct);
        if (session is null)
        {
            return OperationResult<AutoAssignStudentsResult>.Fail("Không tìm thấy ca thi.");
        }

        if (session.IsScoreLocked)
        {
            return OperationResult<AutoAssignStudentsResult>.Fail("Ca thi đã khóa bảng điểm, không thể thay đổi danh sách thí sinh.");
        }

        int roomCapacity = session.ExamRoom?.Capacity ?? 0;
        var existingRegs = session.Registrations.ToList();
        var existingStudentIds = existingRegs.Select(r => r.StudentId).ToHashSet();
        var usedSeatNumbers = existingRegs.Select(r => r.SeatNumber).ToHashSet(StringComparer.OrdinalIgnoreCase);

        List<Student> candidates;
        if (request.SpecificStudentIds is { Count: > 0 })
        {
            var idSet = request.SpecificStudentIds.Distinct().ToList();
            var all = await uow.Students.GetAllWithClassAndUserAsync(null, null, ct);
            candidates = all.Where(s => idSet.Contains(s.Id)).OrderBy(s => s.StudentCode).ToList();
        }
        else if (request.ClassId.HasValue && request.ClassId.Value > 0)
        {
            candidates = await uow.Students.GetAllWithClassAndUserAsync(request.ClassId.Value, null, ct);
        }
        else
        {
            return OperationResult<AutoAssignStudentsResult>.Fail("Vui lòng chọn Lớp học hoặc danh sách Sinh viên cần phân bổ.");
        }

        if (candidates.Count == 0)
        {
            return OperationResult<AutoAssignStudentsResult>.Fail("Không có sinh viên nào phù hợp để phân bổ.");
        }

        var candidateIds = candidates.Select(c => c.Id).ToList();
        var timeConflicts = await uow.ExamRegistrations.GetOverlappingStudentRegistrationsAsync(
            candidateIds, session.ExamDate, session.StartTime, session.EndTime, session.Id, ct);
        var timeConflictMap = timeConflicts
            .GroupBy(r => r.StudentId)
            .ToDictionary(g => g.Key, g => g.First());

        var sameSubjectConflicts = await uow.ExamRegistrations.GetSamePeriodSubjectRegistrationsAsync(
            candidateIds, session.ExamPeriodId, session.SubjectId, session.Id, ct);
        var sameSubjectMap = sameSubjectConflicts
            .GroupBy(r => r.StudentId)
            .ToDictionary(g => g.Key, g => g.First());

        var assignResult = new AutoAssignStudentsResult();
        int currentCount = existingRegs.Count;
        int nextSeq = 1;
        string prefix = string.IsNullOrWhiteSpace(request.SeatPrefix) ? "SBD" : request.SeatPrefix.Trim().ToUpperInvariant();

        foreach (var student in candidates)
        {
            if (existingStudentIds.Contains(student.Id))
            {
                assignResult.SkippedReasons.Add($"{student.StudentCode} ({student.FullName}): Đã có trong ca thi này.");
                continue;
            }

            if (sameSubjectMap.TryGetValue(student.Id, out var dupSub))
            {
                assignResult.SkippedReasons.Add($"{student.StudentCode} ({student.FullName}): Đã được xếp thi môn này ở ca '{dupSub.ExamSession?.SessionCode}'.");
                continue;
            }

            if (timeConflictMap.TryGetValue(student.Id, out var conflict))
            {
                assignResult.SkippedReasons.Add($"{student.StudentCode} ({student.FullName}): Trùng khung giờ với ca '{conflict.ExamSession?.SessionCode}' ({conflict.ExamSession?.Subject?.SubjectName}).");
                continue;
            }

            if (currentCount >= roomCapacity)
            {
                assignResult.SkippedReasons.Add($"{student.StudentCode} ({student.FullName}): Phòng {session.ExamRoom?.RoomCode} đã đầy ({roomCapacity}/{roomCapacity}).");
                continue;
            }

            string seat;
            do
            {
                seat = $"{prefix}{nextSeq:000}";
                nextSeq++;
            } while (usedSeatNumbers.Contains(seat));
            usedSeatNumbers.Add(seat);

            await uow.ExamRegistrations.AddAsync(new ExamRegistration
            {
                ExamSessionId = session.Id,
                StudentId = student.Id,
                SeatNumber = seat,
                AttendanceStatus = AttendanceStatus.Registered,
                Score = null,
                UpdatedAt = DateTime.Now
            }, ct);

            existingStudentIds.Add(student.Id);
            currentCount++;
            assignResult.AssignedCount++;
        }

        if (assignResult.AssignedCount > 0)
        {
            await uow.SaveChangesAsync(ct);
        }

        string summary = assignResult.AssignedCount > 0
            ? $"Đã phân bổ thành công {assignResult.AssignedCount} sinh viên (bỏ qua {assignResult.SkippedReasons.Count})."
            : $"Không thể phân bổ sinh viên nào ({assignResult.SkippedReasons.Count} trường hợp bị bỏ qua/trùng lịch).";

        return OperationResult<AutoAssignStudentsResult>.Ok(assignResult, summary);
    }

    public async Task<OperationResult> RemoveRegistrationAsync(int registrationId, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var reg = await uow.ExamRegistrations.GetByIdAsync(registrationId, ct);
        if (reg is null) return OperationResult.Fail("Không tìm thấy thí sinh trong ca thi.");

        var session = await uow.ExamSessions.GetByIdAsync(reg.ExamSessionId, ct);
        if (session?.IsScoreLocked == true)
        {
            return OperationResult.Fail("Ca thi đã khóa bảng điểm, không thể xóa thí sinh.");
        }
        if (reg.Score.HasValue)
        {
            return OperationResult.Fail("Không thể xóa thí sinh đã có điểm thi.");
        }

        uow.ExamRegistrations.Remove(reg);
        await uow.SaveChangesAsync(ct);
        return OperationResult.Ok("Đã xóa thí sinh khỏi ca thi.");
    }

    // ==================== PROCTOR & STUDENT SCHEDULES ====================
    public async Task<List<ProctorScheduleDto>> GetProctorScheduleAsync(int lecturerId, int? periodId = null, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var sessions = await uow.ExamSessions.GetProctorSessionsAsync(lecturerId, periodId, ct);
        return sessions.Select(s =>
        {
            bool isP1 = s.Proctor1Id == lecturerId;
            return new ProctorScheduleDto
            {
                ExamSessionId = s.Id,
                SessionCode = s.SessionCode,
                PeriodName = s.ExamPeriod?.PeriodName ?? string.Empty,
                SubjectCode = s.Subject?.SubjectCode ?? string.Empty,
                SubjectName = s.Subject?.SubjectName ?? string.Empty,
                ExamDate = s.ExamDate,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                RoomCode = s.ExamRoom?.RoomCode ?? string.Empty,
                RoomName = s.ExamRoom?.RoomName ?? string.Empty,
                Building = s.ExamRoom?.Building ?? string.Empty,
                RoleInRoom = isP1 ? "Giám thị 1" : "Giám thị 2",
                CoProctorName = isP1 ? (s.Proctor2?.FullName ?? "Chưa phân công") : (s.Proctor1?.FullName ?? string.Empty),
                StudentCount = s.Registrations.Count
            };
        }).ToList();
    }

    public async Task<List<StudentScheduleDto>> GetStudentScheduleAsync(int studentId, int? periodId = null, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var regs = await uow.ExamRegistrations.GetByStudentWithDetailsAsync(studentId, periodId, ct);
        return regs.Select(r =>
        {
            var s = r.ExamSession!;
            var proctors = s.Proctor2 is null
                ? s.Proctor1?.FullName ?? string.Empty
                : $"{s.Proctor1?.FullName} / {s.Proctor2?.FullName}";
            return new StudentScheduleDto
            {
                ExamRegistrationId = r.Id,
                SessionCode = s.SessionCode,
                PeriodName = s.ExamPeriod?.PeriodName ?? string.Empty,
                SubjectCode = s.Subject?.SubjectCode ?? string.Empty,
                SubjectName = s.Subject?.SubjectName ?? string.Empty,
                Credits = s.Subject?.Credits ?? 0,
                ExamDate = s.ExamDate,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                RoomCode = s.ExamRoom?.RoomCode ?? string.Empty,
                Building = s.ExamRoom?.Building ?? string.Empty,
                SeatNumber = r.SeatNumber,
                ProctorInfo = proctors
            };
        }).ToList();
    }

    private static ExamSessionDto MapSession(ExamSession s) => new()
    {
        Id = s.Id,
        SessionCode = s.SessionCode,
        ExamPeriodId = s.ExamPeriodId,
        PeriodName = s.ExamPeriod?.PeriodName ?? string.Empty,
        SubjectId = s.SubjectId,
        SubjectCode = s.Subject?.SubjectCode ?? string.Empty,
        SubjectName = s.Subject?.SubjectName ?? string.Empty,
        ExamRoomId = s.ExamRoomId,
        RoomCode = s.ExamRoom?.RoomCode ?? string.Empty,
        RoomName = s.ExamRoom?.RoomName ?? string.Empty,
        RoomCapacity = s.ExamRoom?.Capacity ?? 0,
        ExamPaperId = s.ExamPaperId,
        ExamPaperCode = s.ExamPaper?.PaperCode,
        ExamDate = s.ExamDate,
        StartTime = s.StartTime,
        EndTime = s.EndTime,
        Proctor1Id = s.Proctor1Id,
        Proctor1Name = s.Proctor1?.FullName ?? string.Empty,
        Proctor2Id = s.Proctor2Id,
        Proctor2Name = s.Proctor2?.FullName,
        RegisteredCount = s.Registrations.Count,
        IsScoreLocked = s.IsScoreLocked,
        Note = s.Note
    };
}
