using Microsoft.AspNetCore.Mvc;
using TimeKeepingAPI.DTOs;
using TimeKeepingAPI.Services;

namespace TimeKeepingAPI.Controllers
{
    [ApiController]
    [Route("api/timelogs")]
    [Produces("application/json")]
    public class TimeLogsController : ControllerBase
    {
        private readonly ITimeLogService    _timeLogService;
        private readonly IEmployeeService   _employeeService;

        public TimeLogsController(ITimeLogService timeLogService, IEmployeeService employeeService)
        {
            _timeLogService  = timeLogService;
            _employeeService = employeeService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<TimeLogDto>>), 200)]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? empID     = null,
            [FromQuery] DateTime? date    = null,
            [FromQuery] string? punchType = null,
            [FromQuery] int page          = 1,
            [FromQuery] int pageSize      = 20)
        {
            if (page < 1)     page     = 1;
            if (pageSize < 1) pageSize = 20;
            if (pageSize > 100) pageSize = 100;

            var query = new TimeLogQueryParams
            {
                EmpID     = empID,
                Date      = date,
                PunchType = punchType
            };

            var result = await _timeLogService.GetLogsAsync(query, page, pageSize);
            return Ok(new ApiResponse<PagedResult<TimeLogDto>>
            {
                Success = true,
                Message = "Time logs retrieved successfully.",
                Data    = result
            });
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<TimeLogDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        public async Task<IActionResult> GetById(int id)
        {
            var log = await _timeLogService.GetLogByIdAsync(id);
            if (log is null)
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Time log with ID {id} was not found."
                });

            return Ok(new ApiResponse<TimeLogDto>
            {
                Success = true,
                Message = "Time log retrieved successfully.",
                Data    = log
            });
        }

        [HttpGet("employee/{empID}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<TimeLogDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        public async Task<IActionResult> GetByEmployee(string empID)
        {
            if (!await _employeeService.ExistsAsync(empID))
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Employee with ID '{empID}' was not found."
                });

            var logs = await _timeLogService.GetLogsByEmployeeAsync(empID);
            return Ok(new ApiResponse<IEnumerable<TimeLogDto>>
            {
                Success = true,
                Message = $"Time logs for employee '{empID}' retrieved successfully.",
                Data    = logs
            });
        }

        [HttpPost("punch")]
        [ProducesResponseType(typeof(ApiResponse<TimeLogDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        public async Task<IActionResult> Punch([FromBody] PunchRequest request)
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

            if (!await _employeeService.ExistsAsync(request.EmpID))
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Employee with ID '{request.EmpID}' was not found."
                });

            var log = await _timeLogService.PunchAsync(request);
            return CreatedAtAction(
                nameof(GetById),
                new { id = log.Id },
                new ApiResponse<TimeLogDto>
                {
                    Success = true,
                    Message = $"Punch {log.PunchType} recorded for {log.EmployeeName}.",
                    Data    = log
                });
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<object>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _timeLogService.DeleteLogAsync(id);
            if (!deleted)
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Time log with ID {id} was not found."
                });

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = $"Time log {id} deleted successfully."
            });
        }
    }
}
