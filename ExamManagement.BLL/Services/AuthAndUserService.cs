using ExamManagement.BLL.Interfaces;
using ExamManagement.DAL.Interfaces;
using ExamManagement.Models.DTOs;
using ExamManagement.Models.Entities;
using ExamManagement.Models.Enums;
using ExamManagement.Models.Security;
using Microsoft.EntityFrameworkCore;

namespace ExamManagement.BLL.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWorkFactory _uowFactory;

    public AuthService(IUnitOfWorkFactory uowFactory)
    {
        _uowFactory = uowFactory;
    }

    public async Task<OperationResult<CurrentUserSession>> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return OperationResult<CurrentUserSession>.Fail("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");
        }

        await using var uow = _uowFactory.Create();
        var user = await uow.Users.GetByUsernameWithProfilesAsync(request.Username.Trim(), ct);
        if (user is null)
        {
            return OperationResult<CurrentUserSession>.Fail("Tên đăng nhập hoặc mật khẩu không chính xác.");
        }

        if (!user.IsActive)
        {
            return OperationResult<CurrentUserSession>.Fail("Tài khoản đã bị khóa. Vui lòng liên hệ Quản trị viên.");
        }

        if (!PasswordHasher.Verify(request.Password, user.PasswordHash))
        {
            return OperationResult<CurrentUserSession>.Fail("Tên đăng nhập hoặc mật khẩu không chính xác.");
        }

        var session = new CurrentUserSession
        {
            UserId = user.Id,
            Username = user.Username,
            FullName = user.FullName,
            Role = user.Role,
            StudentId = user.StudentProfile?.Id,
            StudentCode = user.StudentProfile?.StudentCode,
            LecturerId = user.LecturerProfile?.Id,
            LecturerCode = user.LecturerProfile?.LecturerCode
        };

        return OperationResult<CurrentUserSession>.Ok(session, "Đăng nhập thành công.");
    }

    public async Task<OperationResult> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.CurrentPassword) || string.IsNullOrWhiteSpace(request.NewPassword))
        {
            return OperationResult.Fail("Vui lòng nhập đầy đủ mật khẩu hiện tại và mật khẩu mới.");
        }

        if (request.NewPassword.Length < 6)
        {
            return OperationResult.Fail("Mật khẩu mới phải có ít nhất 6 ký tự.");
        }

        if (request.NewPassword != request.ConfirmPassword)
        {
            return OperationResult.Fail("Xác nhận mật khẩu mới không khớp.");
        }

        await using var uow = _uowFactory.Create();
        var user = await uow.Users.GetByIdAsync(request.UserId, ct);
        if (user is null)
        {
            return OperationResult.Fail("Không tìm thấy tài khoản.");
        }

        if (!PasswordHasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            return OperationResult.Fail("Mật khẩu hiện tại không đúng.");
        }

        user.PasswordHash = PasswordHasher.Hash(request.NewPassword);
        uow.Users.Update(user);
        await uow.SaveChangesAsync(ct);

        return OperationResult.Ok("Đổi mật khẩu thành công.");
    }
}

public class UserService : IUserService
{
    private readonly IUnitOfWorkFactory _uowFactory;

    public UserService(IUnitOfWorkFactory uowFactory)
    {
        _uowFactory = uowFactory;
    }

    public async Task<List<UserDto>> GetAllAsync(UserRole? role = null, string? keyword = null, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var query = uow.Users.Query().AsNoTracking();

        if (role.HasValue)
        {
            query = query.Where(u => u.Role == role.Value);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(u => u.Username.Contains(kw) || u.FullName.Contains(kw) || (u.Email != null && u.Email.Contains(kw)));
        }

        var users = await query.OrderBy(u => u.Role).ThenBy(u => u.Username).ToListAsync(ct);
        return users.Select(u => new UserDto
        {
            Id = u.Id,
            Username = u.Username,
            FullName = u.FullName,
            Email = u.Email,
            Phone = u.Phone,
            Role = u.Role,
            IsActive = u.IsActive,
            CreatedAt = u.CreatedAt
        }).ToList();
    }

    public async Task<OperationResult<int>> SaveAsync(SaveUserRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.FullName))
        {
            return OperationResult<int>.Fail("Tên đăng nhập và Họ tên không được để trống.");
        }

        var username = request.Username.Trim();
        await using var uow = _uowFactory.Create();

        var exists = await uow.Users.AnyAsync(u => u.Username == username && u.Id != request.Id, ct);
        if (exists)
        {
            return OperationResult<int>.Fail($"Tên đăng nhập '{username}' đã tồn tại.");
        }

        if (request.Id == 0)
        {
            if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
            {
                return OperationResult<int>.Fail("Mật khẩu khởi tạo phải có ít nhất 6 ký tự.");
            }

            var entity = new User
            {
                Username = username,
                PasswordHash = PasswordHasher.Hash(request.Password),
                FullName = request.FullName.Trim(),
                Email = request.Email?.Trim(),
                Phone = request.Phone?.Trim(),
                Role = request.Role,
                IsActive = request.IsActive,
                CreatedAt = DateTime.Now
            };
            await uow.Users.AddAsync(entity, ct);
            await uow.SaveChangesAsync(ct);
            return OperationResult<int>.Ok(entity.Id, "Tạo tài khoản thành công.");
        }
        else
        {
            var entity = await uow.Users.GetByIdAsync(request.Id, ct);
            if (entity is null)
            {
                return OperationResult<int>.Fail("Không tìm thấy tài khoản cần cập nhật.");
            }

            entity.Username = username;
            entity.FullName = request.FullName.Trim();
            entity.Email = request.Email?.Trim();
            entity.Phone = request.Phone?.Trim();
            entity.Role = request.Role;
            entity.IsActive = request.IsActive;

            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                if (request.Password.Length < 6)
                {
                    return OperationResult<int>.Fail("Mật khẩu mới phải có ít nhất 6 ký tự.");
                }
                entity.PasswordHash = PasswordHasher.Hash(request.Password);
            }

            uow.Users.Update(entity);
            await uow.SaveChangesAsync(ct);
            return OperationResult<int>.Ok(entity.Id, "Cập nhật tài khoản thành công.");
        }
    }

    public async Task<OperationResult> ResetPasswordAsync(int userId, string newPassword, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
        {
            return OperationResult.Fail("Mật khẩu mới phải có ít nhất 6 ký tự.");
        }

        await using var uow = _uowFactory.Create();
        var user = await uow.Users.GetByIdAsync(userId, ct);
        if (user is null) return OperationResult.Fail("Không tìm thấy tài khoản.");

        user.PasswordHash = PasswordHasher.Hash(newPassword);
        uow.Users.Update(user);
        await uow.SaveChangesAsync(ct);
        return OperationResult.Ok("Đặt lại mật khẩu thành công.");
    }

    public async Task<OperationResult> ToggleActiveAsync(int userId, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var user = await uow.Users.GetByIdAsync(userId, ct);
        if (user is null) return OperationResult.Fail("Không tìm thấy tài khoản.");

        user.IsActive = !user.IsActive;
        uow.Users.Update(user);
        await uow.SaveChangesAsync(ct);
        return OperationResult.Ok(user.IsActive ? "Đã mở khóa tài khoản." : "Đã khóa tài khoản.");
    }

    public async Task<OperationResult> DeleteAsync(int userId, int currentUserId, CancellationToken ct = default)
    {
        if (userId == currentUserId)
        {
            return OperationResult.Fail("Không thể tự xóa tài khoản đang đăng nhập.");
        }

        await using var uow = _uowFactory.Create();
        var user = await uow.Users.GetByIdAsync(userId, ct);
        if (user is null) return OperationResult.Fail("Không tìm thấy tài khoản.");

        var linkedStudent = await uow.Students.FirstOrDefaultAsync(s => s.UserId == userId, ct);
        var linkedLecturer = await uow.Lecturers.FirstOrDefaultAsync(l => l.UserId == userId, ct);
        var hasAudits = await uow.ScoreAuditLogs.AnyAsync(a => a.ChangedByUserId == userId, ct);

        if (linkedStudent is not null || linkedLecturer is not null || hasAudits)
        {
            return OperationResult.Fail("Tài khoản đã liên kết với hồ sơ Sinh viên/Giảng viên hoặc lịch sử sửa điểm. Hãy dùng chức năng Khóa tài khoản thay vì xóa.");
        }

        uow.Users.Remove(user);
        await uow.SaveChangesAsync(ct);
        return OperationResult.Ok("Đã xóa tài khoản.");
    }
}
