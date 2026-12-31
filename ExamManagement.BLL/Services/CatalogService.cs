using ExamManagement.BLL.Interfaces;
using ExamManagement.DAL.Interfaces;
using ExamManagement.Models.DTOs;
using ExamManagement.Models.Entities;
using ExamManagement.Models.Enums;
using ExamManagement.Models.Security;
using Microsoft.EntityFrameworkCore;

namespace ExamManagement.BLL.Services;

public class CatalogService : ICatalogService
{
    private readonly IUnitOfWorkFactory _uowFactory;

    public CatalogService(IUnitOfWorkFactory uowFactory)
    {
        _uowFactory = uowFactory;
    }

    // ==================== CLASSES ====================
    public async Task<List<StudentClassDto>> GetClassesAsync(string? keyword = null, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var query = uow.StudentClasses.Query().AsNoTracking().Include(c => c.Students).AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(c => c.ClassCode.Contains(kw) || c.ClassName.Contains(kw) || c.Department.Contains(kw));
        }

        var list = await query.OrderBy(c => c.ClassCode).ToListAsync(ct);
        return list.Select(c => new StudentClassDto
        {
            Id = c.Id,
            ClassCode = c.ClassCode,
            ClassName = c.ClassName,
            Department = c.Department,
            AcademicYear = c.AcademicYear,
            StudentCount = c.Students.Count
        }).ToList();
    }

    public async Task<OperationResult<int>> SaveClassAsync(StudentClassDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.ClassCode) || string.IsNullOrWhiteSpace(dto.ClassName))
        {
            return OperationResult<int>.Fail("Mã lớp và Tên lớp không được để trống.");
        }

        var code = dto.ClassCode.Trim().ToUpperInvariant();
        await using var uow = _uowFactory.Create();

        if (await uow.StudentClasses.AnyAsync(c => c.ClassCode == code && c.Id != dto.Id, ct))
        {
            return OperationResult<int>.Fail($"Mã lớp '{code}' đã tồn tại.");
        }

        if (dto.Id == 0)
        {
            var entity = new StudentClass
            {
                ClassCode = code,
                ClassName = dto.ClassName.Trim(),
                Department = dto.Department.Trim(),
                AcademicYear = dto.AcademicYear.Trim()
            };
            await uow.StudentClasses.AddAsync(entity, ct);
            await uow.SaveChangesAsync(ct);
            return OperationResult<int>.Ok(entity.Id, "Thêm lớp học thành công.");
        }
        else
        {
            var entity = await uow.StudentClasses.GetByIdAsync(dto.Id, ct);
            if (entity is null) return OperationResult<int>.Fail("Không tìm thấy lớp học.");

            entity.ClassCode = code;
            entity.ClassName = dto.ClassName.Trim();
            entity.Department = dto.Department.Trim();
            entity.AcademicYear = dto.AcademicYear.Trim();
            uow.StudentClasses.Update(entity);
            await uow.SaveChangesAsync(ct);
            return OperationResult<int>.Ok(entity.Id, "Cập nhật lớp học thành công.");
        }
    }

    public async Task<OperationResult> DeleteClassAsync(int id, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var entity = await uow.StudentClasses.GetByIdAsync(id, ct);
        if (entity is null) return OperationResult.Fail("Không tìm thấy lớp học.");

        if (await uow.Students.AnyAsync(s => s.ClassId == id, ct))
        {
            return OperationResult.Fail("Không thể xóa lớp đang có sinh viên.");
        }

        uow.StudentClasses.Remove(entity);
        await uow.SaveChangesAsync(ct);
        return OperationResult.Ok("Đã xóa lớp học.");
    }

    // ==================== STUDENTS ====================
    public async Task<List<StudentDto>> GetStudentsAsync(int? classId = null, string? keyword = null, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var list = await uow.Students.GetAllWithClassAndUserAsync(classId, keyword, ct);
        return list.Select(s => new StudentDto
        {
            Id = s.Id,
            StudentCode = s.StudentCode,
            FullName = s.FullName,
            DateOfBirth = s.DateOfBirth,
            Gender = s.Gender,
            Email = s.Email,
            Phone = s.Phone,
            ClassId = s.ClassId,
            ClassCode = s.StudentClass?.ClassCode ?? string.Empty,
            ClassName = s.StudentClass?.ClassName ?? string.Empty,
            UserId = s.UserId,
            Username = s.User?.Username
        }).ToList();
    }

    public async Task<OperationResult<int>> SaveStudentAsync(StudentDto dto, bool autoCreateAccount = true, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.StudentCode) || string.IsNullOrWhiteSpace(dto.FullName))
        {
            return OperationResult<int>.Fail("Mã sinh viên và Họ tên không được để trống.");
        }
        if (dto.ClassId <= 0)
        {
            return OperationResult<int>.Fail("Vui lòng chọn Lớp học cho sinh viên.");
        }

        var code = dto.StudentCode.Trim().ToUpperInvariant();
        await using var uow = _uowFactory.Create();

        if (await uow.Students.AnyAsync(s => s.StudentCode == code && s.Id != dto.Id, ct))
        {
            return OperationResult<int>.Fail($"Mã sinh viên '{code}' đã tồn tại.");
        }

        if (dto.Id == 0)
        {
            await uow.BeginTransactionAsync(ct);
            try
            {
                int? userId = dto.UserId;
                if (autoCreateAccount && !userId.HasValue)
                {
                    var username = code.ToLowerInvariant();
                    if (!await uow.Users.AnyAsync(u => u.Username == username, ct))
                    {
                        var user = new User
                        {
                            Username = username,
                            PasswordHash = PasswordHasher.Hash("Sv@123456"),
                            FullName = dto.FullName.Trim(),
                            Email = dto.Email?.Trim(),
                            Phone = dto.Phone?.Trim(),
                            Role = UserRole.Student,
                            IsActive = true
                        };
                        await uow.Users.AddAsync(user, ct);
                        await uow.SaveChangesAsync(ct);
                        userId = user.Id;
                    }
                }

                var entity = new Student
                {
                    StudentCode = code,
                    FullName = dto.FullName.Trim(),
                    DateOfBirth = dto.DateOfBirth.Date,
                    Gender = string.IsNullOrWhiteSpace(dto.Gender) ? "Nam" : dto.Gender.Trim(),
                    Email = dto.Email?.Trim(),
                    Phone = dto.Phone?.Trim(),
                    ClassId = dto.ClassId,
                    UserId = userId
                };
                await uow.Students.AddAsync(entity, ct);
                await uow.SaveChangesAsync(ct);
                await uow.CommitTransactionAsync(ct);

                var accNote = userId.HasValue ? $" (Tài khoản: {code.ToLowerInvariant()} / Sv@123456)" : string.Empty;
                return OperationResult<int>.Ok(entity.Id, $"Thêm sinh viên thành công.{accNote}");
            }
            catch
            {
                await uow.RollbackTransactionAsync(ct);
                throw;
            }
        }
        else
        {
            var entity = await uow.Students.GetByIdAsync(dto.Id, ct);
            if (entity is null) return OperationResult<int>.Fail("Không tìm thấy sinh viên.");

            entity.StudentCode = code;
            entity.FullName = dto.FullName.Trim();
            entity.DateOfBirth = dto.DateOfBirth.Date;
            entity.Gender = string.IsNullOrWhiteSpace(dto.Gender) ? "Nam" : dto.Gender.Trim();
            entity.Email = dto.Email?.Trim();
            entity.Phone = dto.Phone?.Trim();
            entity.ClassId = dto.ClassId;
            uow.Students.Update(entity);

            if (entity.UserId.HasValue)
            {
                var user = await uow.Users.GetByIdAsync(entity.UserId.Value, ct);
                if (user is not null)
                {
                    user.FullName = entity.FullName;
                    user.Email = entity.Email;
                    user.Phone = entity.Phone;
                    uow.Users.Update(user);
                }
            }

            await uow.SaveChangesAsync(ct);
            return OperationResult<int>.Ok(entity.Id, "Cập nhật sinh viên thành công.");
        }
    }

    public async Task<OperationResult> DeleteStudentAsync(int id, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var entity = await uow.Students.GetByIdAsync(id, ct);
        if (entity is null) return OperationResult.Fail("Không tìm thấy sinh viên.");

        if (await uow.ExamRegistrations.AnyAsync(r => r.StudentId == id, ct))
        {
            return OperationResult.Fail("Không thể xóa sinh viên đã có lịch thi hoặc điểm thi.");
        }

        var linkedUserId = entity.UserId;
        uow.Students.Remove(entity);
        await uow.SaveChangesAsync(ct);

        if (linkedUserId.HasValue)
        {
            var user = await uow.Users.GetByIdAsync(linkedUserId.Value, ct);
            if (user is not null && !await uow.ScoreAuditLogs.AnyAsync(a => a.ChangedByUserId == user.Id, ct))
            {
                uow.Users.Remove(user);
                await uow.SaveChangesAsync(ct);
            }
        }

        return OperationResult.Ok("Đã xóa sinh viên.");
    }

    // ==================== LECTURERS ====================
    public async Task<List<LecturerDto>> GetLecturersAsync(string? keyword = null, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var list = await uow.Lecturers.GetAllWithUserAsync(keyword, ct);
        return list.Select(l => new LecturerDto
        {
            Id = l.Id,
            LecturerCode = l.LecturerCode,
            FullName = l.FullName,
            Department = l.Department,
            Degree = l.Degree,
            Email = l.Email,
            Phone = l.Phone,
            UserId = l.UserId,
            Username = l.User?.Username
        }).ToList();
    }

    public async Task<OperationResult<int>> SaveLecturerAsync(LecturerDto dto, bool autoCreateAccount = true, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.LecturerCode) || string.IsNullOrWhiteSpace(dto.FullName))
        {
            return OperationResult<int>.Fail("Mã giảng viên và Họ tên không được để trống.");
        }

        var code = dto.LecturerCode.Trim().ToUpperInvariant();
        await using var uow = _uowFactory.Create();

        if (await uow.Lecturers.AnyAsync(l => l.LecturerCode == code && l.Id != dto.Id, ct))
        {
            return OperationResult<int>.Fail($"Mã giảng viên '{code}' đã tồn tại.");
        }

        if (dto.Id == 0)
        {
            await uow.BeginTransactionAsync(ct);
            try
            {
                int? userId = dto.UserId;
                if (autoCreateAccount && !userId.HasValue)
                {
                    var username = code.ToLowerInvariant();
                    if (!await uow.Users.AnyAsync(u => u.Username == username, ct))
                    {
                        var user = new User
                        {
                            Username = username,
                            PasswordHash = PasswordHasher.Hash("Gv@123456"),
                            FullName = dto.FullName.Trim(),
                            Email = dto.Email?.Trim(),
                            Phone = dto.Phone?.Trim(),
                            Role = UserRole.Lecturer,
                            IsActive = true
                        };
                        await uow.Users.AddAsync(user, ct);
                        await uow.SaveChangesAsync(ct);
                        userId = user.Id;
                    }
                }

                var entity = new Lecturer
                {
                    LecturerCode = code,
                    FullName = dto.FullName.Trim(),
                    Department = dto.Department.Trim(),
                    Degree = string.IsNullOrWhiteSpace(dto.Degree) ? "Thạc sĩ" : dto.Degree.Trim(),
                    Email = dto.Email?.Trim(),
                    Phone = dto.Phone?.Trim(),
                    UserId = userId
                };
                await uow.Lecturers.AddAsync(entity, ct);
                await uow.SaveChangesAsync(ct);
                await uow.CommitTransactionAsync(ct);

                var accNote = userId.HasValue ? $" (Tài khoản: {code.ToLowerInvariant()} / Gv@123456)" : string.Empty;
                return OperationResult<int>.Ok(entity.Id, $"Thêm giảng viên thành công.{accNote}");
            }
            catch
            {
                await uow.RollbackTransactionAsync(ct);
                throw;
            }
        }
        else
        {
            var entity = await uow.Lecturers.GetByIdAsync(dto.Id, ct);
            if (entity is null) return OperationResult<int>.Fail("Không tìm thấy giảng viên.");

            entity.LecturerCode = code;
            entity.FullName = dto.FullName.Trim();
            entity.Department = dto.Department.Trim();
            entity.Degree = dto.Degree.Trim();
            entity.Email = dto.Email?.Trim();
            entity.Phone = dto.Phone?.Trim();
            uow.Lecturers.Update(entity);

            if (entity.UserId.HasValue)
            {
                var user = await uow.Users.GetByIdAsync(entity.UserId.Value, ct);
                if (user is not null)
                {
                    user.FullName = entity.FullName;
                    user.Email = entity.Email;
                    user.Phone = entity.Phone;
                    uow.Users.Update(user);
                }
            }

            await uow.SaveChangesAsync(ct);
            return OperationResult<int>.Ok(entity.Id, "Cập nhật giảng viên thành công.");
        }
    }

    public async Task<OperationResult> DeleteLecturerAsync(int id, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var entity = await uow.Lecturers.GetByIdAsync(id, ct);
        if (entity is null) return OperationResult.Fail("Không tìm thấy giảng viên.");

        var isProctor = await uow.ExamSessions.AnyAsync(s => s.Proctor1Id == id || s.Proctor2Id == id, ct);
        var hasQuestions = await uow.Questions.AnyAsync(q => q.CreatedByLecturerId == id, ct);
        var hasPapers = await uow.ExamPapers.AnyAsync(p => p.CreatedByLecturerId == id, ct);

        if (isProctor || hasQuestions || hasPapers)
        {
            return OperationResult.Fail("Không thể xóa giảng viên đang có lịch coi thi, câu hỏi hoặc đề thi trong hệ thống.");
        }

        uow.Lecturers.Remove(entity);
        await uow.SaveChangesAsync(ct);
        return OperationResult.Ok("Đã xóa giảng viên.");
    }

    // ==================== SUBJECTS & CHAPTERS ====================
    public async Task<List<SubjectDto>> GetSubjectsAsync(string? keyword = null, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var list = await uow.Subjects.GetAllWithStatsAsync(keyword, ct);
        return list.Select(s => new SubjectDto
        {
            Id = s.Id,
            SubjectCode = s.SubjectCode,
            SubjectName = s.SubjectName,
            Credits = s.Credits,
            PassScore = s.PassScore,
            Description = s.Description,
            ChapterCount = s.Chapters.Count,
            QuestionCount = s.Questions.Count(q => q.IsActive)
        }).ToList();
    }

    public async Task<OperationResult<int>> SaveSubjectAsync(SubjectDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.SubjectCode) || string.IsNullOrWhiteSpace(dto.SubjectName))
        {
            return OperationResult<int>.Fail("Mã môn học và Tên môn học không được để trống.");
        }
        if (dto.Credits <= 0 || dto.Credits > 15)
        {
            return OperationResult<int>.Fail("Số tín chỉ phải nằm trong khoảng 1 - 15.");
        }
        if (dto.PassScore < 0 || dto.PassScore > 10)
        {
            return OperationResult<int>.Fail("Điểm đạt (ngưỡng đậu) phải từ 0 đến 10.");
        }

        var code = dto.SubjectCode.Trim().ToUpperInvariant();
        await using var uow = _uowFactory.Create();

        if (await uow.Subjects.AnyAsync(s => s.SubjectCode == code && s.Id != dto.Id, ct))
        {
            return OperationResult<int>.Fail($"Mã môn học '{code}' đã tồn tại.");
        }

        if (dto.Id == 0)
        {
            var entity = new Subject
            {
                SubjectCode = code,
                SubjectName = dto.SubjectName.Trim(),
                Credits = dto.Credits,
                PassScore = dto.PassScore,
                Description = dto.Description?.Trim()
            };
            await uow.Subjects.AddAsync(entity, ct);
            await uow.SaveChangesAsync(ct);
            return OperationResult<int>.Ok(entity.Id, "Thêm môn học thành công.");
        }
        else
        {
            var entity = await uow.Subjects.GetByIdAsync(dto.Id, ct);
            if (entity is null) return OperationResult<int>.Fail("Không tìm thấy môn học.");

            entity.SubjectCode = code;
            entity.SubjectName = dto.SubjectName.Trim();
            entity.Credits = dto.Credits;
            entity.PassScore = dto.PassScore;
            entity.Description = dto.Description?.Trim();
            uow.Subjects.Update(entity);
            await uow.SaveChangesAsync(ct);
            return OperationResult<int>.Ok(entity.Id, "Cập nhật môn học thành công.");
        }
    }

    public async Task<OperationResult> DeleteSubjectAsync(int id, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var entity = await uow.Subjects.GetByIdAsync(id, ct);
        if (entity is null) return OperationResult.Fail("Không tìm thấy môn học.");

        if (await uow.Questions.AnyAsync(q => q.SubjectId == id, ct)
            || await uow.ExamPapers.AnyAsync(p => p.SubjectId == id, ct)
            || await uow.ExamSessions.AnyAsync(s => s.SubjectId == id, ct))
        {
            return OperationResult.Fail("Không thể xóa môn học đã có câu hỏi, đề thi hoặc ca thi.");
        }

        var chapters = await uow.Chapters.FindAsync(c => c.SubjectId == id, ct);
        if (chapters.Count > 0)
        {
            uow.Chapters.RemoveRange(chapters);
        }

        uow.Subjects.Remove(entity);
        await uow.SaveChangesAsync(ct);
        return OperationResult.Ok("Đã xóa môn học.");
    }

    public async Task<List<ChapterDto>> GetChaptersBySubjectAsync(int subjectId, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var list = await uow.Chapters.Query()
            .AsNoTracking()
            .Include(c => c.Subject)
            .Where(c => c.SubjectId == subjectId)
            .OrderBy(c => c.ChapterNumber)
            .ToListAsync(ct);

        return list.Select(c => new ChapterDto
        {
            Id = c.Id,
            SubjectId = c.SubjectId,
            SubjectName = c.Subject?.SubjectName ?? string.Empty,
            ChapterNumber = c.ChapterNumber,
            Title = c.Title
        }).ToList();
    }

    public async Task<OperationResult<int>> SaveChapterAsync(ChapterDto dto, CancellationToken ct = default)
    {
        if (dto.SubjectId <= 0 || dto.ChapterNumber <= 0 || string.IsNullOrWhiteSpace(dto.Title))
        {
            return OperationResult<int>.Fail("Vui lòng nhập đầy đủ Môn học, Số chương (> 0) và Tên chương.");
        }

        await using var uow = _uowFactory.Create();
        if (await uow.Chapters.AnyAsync(c => c.SubjectId == dto.SubjectId && c.ChapterNumber == dto.ChapterNumber && c.Id != dto.Id, ct))
        {
            return OperationResult<int>.Fail($"Chương {dto.ChapterNumber} của môn học này đã tồn tại.");
        }

        if (dto.Id == 0)
        {
            var entity = new Chapter
            {
                SubjectId = dto.SubjectId,
                ChapterNumber = dto.ChapterNumber,
                Title = dto.Title.Trim()
            };
            await uow.Chapters.AddAsync(entity, ct);
            await uow.SaveChangesAsync(ct);
            return OperationResult<int>.Ok(entity.Id, "Thêm chương thành công.");
        }
        else
        {
            var entity = await uow.Chapters.GetByIdAsync(dto.Id, ct);
            if (entity is null) return OperationResult<int>.Fail("Không tìm thấy chương.");

            entity.ChapterNumber = dto.ChapterNumber;
            entity.Title = dto.Title.Trim();
            uow.Chapters.Update(entity);
            await uow.SaveChangesAsync(ct);
            return OperationResult<int>.Ok(entity.Id, "Cập nhật chương thành công.");
        }
    }

    public async Task<OperationResult> DeleteChapterAsync(int id, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var entity = await uow.Chapters.GetByIdAsync(id, ct);
        if (entity is null) return OperationResult.Fail("Không tìm thấy chương.");

        if (await uow.Questions.AnyAsync(q => q.ChapterId == id, ct))
        {
            return OperationResult.Fail("Không thể xóa chương đang được gán cho câu hỏi.");
        }

        uow.Chapters.Remove(entity);
        await uow.SaveChangesAsync(ct);
        return OperationResult.Ok("Đã xóa chương.");
    }

    // ==================== ROOMS ====================
    public async Task<List<ExamRoomDto>> GetRoomsAsync(bool onlyActive = false, string? keyword = null, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var query = uow.ExamRooms.Query().AsNoTracking();

        if (onlyActive)
        {
            query = query.Where(r => r.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(r => r.RoomCode.Contains(kw) || r.RoomName.Contains(kw) || r.Building.Contains(kw));
        }

        var list = await query.OrderBy(r => r.RoomCode).ToListAsync(ct);
        return list.Select(r => new ExamRoomDto
        {
            Id = r.Id,
            RoomCode = r.RoomCode,
            RoomName = r.RoomName,
            Building = r.Building,
            Capacity = r.Capacity,
            IsActive = r.IsActive
        }).ToList();
    }

    public async Task<OperationResult<int>> SaveRoomAsync(ExamRoomDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.RoomCode) || string.IsNullOrWhiteSpace(dto.RoomName))
        {
            return OperationResult<int>.Fail("Mã phòng và Tên phòng không được để trống.");
        }
        if (dto.Capacity <= 0 || dto.Capacity > 500)
        {
            return OperationResult<int>.Fail("Sức chứa phòng thi phải từ 1 đến 500 chỗ.");
        }

        var code = dto.RoomCode.Trim().ToUpperInvariant();
        await using var uow = _uowFactory.Create();

        if (await uow.ExamRooms.AnyAsync(r => r.RoomCode == code && r.Id != dto.Id, ct))
        {
            return OperationResult<int>.Fail($"Mã phòng '{code}' đã tồn tại.");
        }

        if (dto.Id == 0)
        {
            var entity = new ExamRoom
            {
                RoomCode = code,
                RoomName = dto.RoomName.Trim(),
                Building = dto.Building.Trim(),
                Capacity = dto.Capacity,
                IsActive = dto.IsActive
            };
            await uow.ExamRooms.AddAsync(entity, ct);
            await uow.SaveChangesAsync(ct);
            return OperationResult<int>.Ok(entity.Id, "Thêm phòng thi thành công.");
        }
        else
        {
            var entity = await uow.ExamRooms.GetByIdAsync(dto.Id, ct);
            if (entity is null) return OperationResult<int>.Fail("Không tìm thấy phòng thi.");

            entity.RoomCode = code;
            entity.RoomName = dto.RoomName.Trim();
            entity.Building = dto.Building.Trim();
            entity.Capacity = dto.Capacity;
            entity.IsActive = dto.IsActive;
            uow.ExamRooms.Update(entity);
            await uow.SaveChangesAsync(ct);
            return OperationResult<int>.Ok(entity.Id, "Cập nhật phòng thi thành công.");
        }
    }

    public async Task<OperationResult> DeleteRoomAsync(int id, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var entity = await uow.ExamRooms.GetByIdAsync(id, ct);
        if (entity is null) return OperationResult.Fail("Không tìm thấy phòng thi.");

        if (await uow.ExamSessions.AnyAsync(s => s.ExamRoomId == id, ct))
        {
            return OperationResult.Fail("Không thể xóa phòng thi đã được xếp lịch ca thi.");
        }

        uow.ExamRooms.Remove(entity);
        await uow.SaveChangesAsync(ct);
        return OperationResult.Ok("Đã xóa phòng thi.");
    }
}
