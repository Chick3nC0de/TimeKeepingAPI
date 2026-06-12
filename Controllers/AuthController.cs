using Microsoft.AspNetCore.Mvc;
using TimeKeepingAPI.DTOs;
using TimeKeepingAPI.Services;

namespace TimeKeepingAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public AuthController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }
        

        [HttpPost("verify")]
        [ProducesResponseType(typeof(ApiResponse<AuthResponse>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        [ProducesResponseType(typeof(ApiResponse<object>), 401)]
        public async Task<IActionResult> Verify([FromBody] AuthRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Validation failed.",
                    Data    = ModelState.Values
                                .SelectMany(v => v.Errors)
                                .Select(e => e.ErrorMessage)
                });

            var emp = await _employeeService.GetByIdAsync(request.EmpID);
            if (emp is null)
                return Unauthorized(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Access Denied: ID entered is not detected in the system."
                });

            return Ok(new ApiResponse<AuthResponse>
            {
                Success = true,
                Message = $"Welcome, {emp.FullName}!",
                Data    = new AuthResponse
                {
                    EmpID         = emp.EmpID,
                    FullName      = emp.FullName,
                    AssignedHours = emp.AssignedHours,
                    Message       = $"Your assigned hours: {emp.AssignedHours}"
                }
            });
        }
    }
}
