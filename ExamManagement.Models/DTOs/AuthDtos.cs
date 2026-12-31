using ExamManagement.Models.Enums;

namespace ExamManagement.Models.DTOs;

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class CurrentUserSession
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public int? StudentId { get; set; }
    public int? LecturerId { get; set; }
    public string? StudentCode { get; set; }
    public string? LecturerCode { get; set; }
    public string RoleDisplay => Role.ToVietnamese();
}

public class ChangePasswordRequest
{
    public int UserId { get; set; }
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public UserRole Role { get; set; }
    public string RoleDisplay => Role.ToVietnamese();
    public bool IsActive { get; set; }
    public string StatusDisplay => IsActive ? "Hoạt động" : "Đã khóa";
    public DateTime CreatedAt { get; set; }
}

public class SaveUserRequest
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? Password { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
}
