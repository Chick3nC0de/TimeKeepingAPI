using System.ComponentModel.DataAnnotations;
using TimeKeepingAPI.Models;

namespace TimeKeepingAPI.DTOs
{

    public class EmployeeDto
    {
        public string EmpID { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string AssignedHours { get; set; } = string.Empty;
    }

    public class CreateEmployeeRequest
    {
        [Required(ErrorMessage = "Employee ID is required.")]
        [StringLength(10, MinimumLength = 1, ErrorMessage = "Employee ID must be 1–10 characters.")]
        public string EmpID { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Full name must be 2–100 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Assigned hours are required.")]
        [RegularExpression(@"^\d{2}:\d{2}\s*-\s*\d{2}:\d{2}$",
            ErrorMessage = "Assigned hours must follow the format HH:mm - HH:mm (e.g., 08:00 - 17:00).")]
        public string AssignedHours { get; set; } = string.Empty;
    }

    public class UpdateEmployeeRequest
    {
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Full name must be 2–100 characters.")]
        public string? FullName { get; set; }

        [RegularExpression(@"^\d{2}:\d{2}\s*-\s*\d{2}:\d{2}$",
            ErrorMessage = "Assigned hours must follow the format HH:mm - HH:mm (e.g., 08:00 - 17:00).")]
        public string? AssignedHours { get; set; }
    }

    public class TimeLogDto
    {
        public int Id { get; set; }
        public string EmpID { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string PunchType { get; set; } = string.Empty;
        public string Timestamp { get; set; } = string.Empty;
    }

    public class PunchRequest
    {
        [Required(ErrorMessage = "Employee ID is required.")]
        public string EmpID { get; set; } = string.Empty;

        [Required(ErrorMessage = "Punch type is required.")]
        [RegularExpression("^(IN|OUT)$", ErrorMessage = "Punch type must be 'IN' or 'OUT'.")]
        public string PunchType { get; set; } = string.Empty;
    }

    public class TimeLogQueryParams
    {
        public string? EmpID { get; set; }
        public DateTime? Date { get; set; }
        public string? PunchType { get; set; }
    }

    public class AuthRequest
    {
        [Required(ErrorMessage = "Employee ID is required.")]
        public string EmpID { get; set; } = string.Empty;
    }

    public class AuthResponse
    {
        public string EmpID { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string AssignedHours { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
    }

    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}
