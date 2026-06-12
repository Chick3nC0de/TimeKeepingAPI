using TimeKeepingAPI.DTOs;

namespace TimeKeepingAPI.Services
{
    public interface ITimeLogService
    {
        Task<PagedResult<TimeLogDto>> GetLogsAsync(TimeLogQueryParams query, int page, int pageSize);
        Task<IEnumerable<TimeLogDto>> GetLogsByEmployeeAsync(string empID);
        Task<TimeLogDto?> GetLogByIdAsync(int id);
        Task<TimeLogDto> PunchAsync(PunchRequest request);
        Task<bool> DeleteLogAsync(int id);
    }
}
