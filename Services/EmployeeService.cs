using Microsoft.EntityFrameworkCore;
using TimeKeepingAPI.Data;
using TimeKeepingAPI.DTOs;
using TimeKeepingAPI.Models;

namespace TimeKeepingAPI.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly TimeKeepingContext _db;

        public EmployeeService(TimeKeepingContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<EmployeeDto>> GetAllAsync()
        {
            return await _db.Employees
                .OrderBy(e => e.FullName)
                .Select(e => ToDto(e))
                .ToListAsync();
        }

        public async Task<EmployeeDto?> GetByIdAsync(string empID)
        {
            var emp = await _db.Employees.FindAsync(empID);
            return emp is null ? null : ToDto(emp);
        }

        public async Task<EmployeeDto> CreateAsync(CreateEmployeeRequest request)
        {
            var emp = new Employee
            {
                EmpID        = request.EmpID.Trim(),
                FullName     = request.FullName.Trim(),
                AssignedHours = request.AssignedHours.Trim()
            };

            _db.Employees.Add(emp);
            await _db.SaveChangesAsync();
            return ToDto(emp);
        }

        public async Task<EmployeeDto?> UpdateAsync(string empID, UpdateEmployeeRequest request)
        {
            var emp = await _db.Employees.FindAsync(empID);
            if (emp is null) return null;

            if (!string.IsNullOrWhiteSpace(request.FullName))
                emp.FullName = request.FullName.Trim();

            if (!string.IsNullOrWhiteSpace(request.AssignedHours))
                emp.AssignedHours = request.AssignedHours.Trim();

            await _db.SaveChangesAsync();
            return ToDto(emp);
        }

        public async Task<bool> DeleteAsync(string empID)
        {
            var emp = await _db.Employees.FindAsync(empID);
            if (emp is null) return false;

            _db.Employees.Remove(emp);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(string empID) =>
            await _db.Employees.AnyAsync(e => e.EmpID == empID);

        private static EmployeeDto ToDto(Employee e) => new()
        {
            EmpID        = e.EmpID,
            FullName     = e.FullName,
            AssignedHours = e.AssignedHours
        };
    }
}
