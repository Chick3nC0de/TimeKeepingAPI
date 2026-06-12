using Microsoft.AspNetCore.Mvc;
using TimeKeepingAPI.DTOs;
using TimeKeepingAPI.Services;

namespace TimeKeepingAPI.Controllers
{
    [ApiController]
    [Route("api/employees")]
    [Produces("application/json")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<EmployeeDto>>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _employeeService.GetAllAsync();
            return Ok(new ApiResponse<IEnumerable<EmployeeDto>>
            {
                Success = true,
                Message = "Employees retrieved successfully.",
                Data    = employees
            });
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        public async Task<IActionResult> GetById(string id)
        {
            var emp = await _employeeService.GetByIdAsync(id);
            if (emp is null)
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Employee with ID '{id}' was not found."
                });

            return Ok(new ApiResponse<EmployeeDto>
            {
                Success = true,
                Message = "Employee retrieved successfully.",
                Data    = emp
            });
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        [ProducesResponseType(typeof(ApiResponse<object>), 409)]
        public async Task<IActionResult> Create([FromBody] CreateEmployeeRequest request)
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

            if (await _employeeService.ExistsAsync(request.EmpID))
                return Conflict(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Employee ID '{request.EmpID}' is already in use."
                });

            var created = await _employeeService.CreateAsync(request);
            return CreatedAtAction(
                nameof(GetById),
                new { id = created.EmpID },
                new ApiResponse<EmployeeDto>
                {
                    Success = true,
                    Message = "Employee created successfully.",
                    Data    = created
                });
        }

        [HttpPatch("{id}")]
        [ProducesResponseType(typeof(ApiResponse<EmployeeDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateEmployeeRequest request)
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

            var updated = await _employeeService.UpdateAsync(id, request);
            if (updated is null)
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Employee with ID '{id}' was not found."
                });

            return Ok(new ApiResponse<EmployeeDto>
            {
                Success = true,
                Message = "Employee updated successfully.",
                Data    = updated
            });
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<object>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        public async Task<IActionResult> Delete(string id)
        {
            var deleted = await _employeeService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Employee with ID '{id}' was not found."
                });

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = $"Employee '{id}' deleted successfully."
            });
        }
    }
}
