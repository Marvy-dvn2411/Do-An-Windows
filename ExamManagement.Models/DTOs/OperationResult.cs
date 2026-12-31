namespace ExamManagement.Models.DTOs;

public class OperationResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<string> Errors { get; set; } = new();

    public static OperationResult Ok(string message = "Thành công.") => new()
    {
        Success = true,
        Message = message
    };

    public static OperationResult Fail(string message, IEnumerable<string>? errors = null) => new()
    {
        Success = false,
        Message = message,
        Errors = errors?.ToList() ?? new List<string>()
    };
}

public class OperationResult<T> : OperationResult
{
    public T? Data { get; set; }

    public static OperationResult<T> Ok(T data, string message = "Thành công.") => new()
    {
        Success = true,
        Message = message,
        Data = data
    };

    public new static OperationResult<T> Fail(string message, IEnumerable<string>? errors = null) => new()
    {
        Success = false,
        Message = message,
        Errors = errors?.ToList() ?? new List<string>()
    };
}

public class DatabaseConfigDto
{
    public string Server { get; set; } = @".\SQLEXPRESS";
    public string Database { get; set; } = "ExamManagementDb";
    public bool IntegratedSecurity { get; set; } = true;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool TrustServerCertificate { get; set; } = true;

    public string BuildConnectionString()
    {
        if (IntegratedSecurity)
        {
            return $"Server={Server};Database={Database};Trusted_Connection=True;TrustServerCertificate={(TrustServerCertificate ? "True" : "False")};MultipleActiveResultSets=True;";
        }

        return $"Server={Server};Database={Database};User Id={Username};Password={Password};TrustServerCertificate={(TrustServerCertificate ? "True" : "False")};MultipleActiveResultSets=True;";
    }
}
