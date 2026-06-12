using TimeKeepingAPI.DTOs;
using TimeKeepingAPI.Models;

namespace TimeKeepingAPI.Services
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeDto>> GetAllAsync();
        Task<EmployeeDto?> GetByIdAsync(string empID);
        Task<EmployeeDto> CreateAsync(CreateEmployeeRequest request);
        Task<EmployeeDto?> UpdateAsync(string empID, UpdateEmployeeRequest request);
        Task<bool> DeleteAsync(string empID);
        Task<bool> ExistsAsync(string empID);
    }
}
