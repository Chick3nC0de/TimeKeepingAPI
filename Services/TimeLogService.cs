using Microsoft.EntityFrameworkCore;
using TimeKeepingAPI.Data;
using TimeKeepingAPI.DTOs;
using TimeKeepingAPI.Models;

namespace TimeKeepingAPI.Services
{
    public class TimeLogService : ITimeLogService
    {
        private readonly TimeKeepingContext _db;

        public TimeLogService(TimeKeepingContext db)
        {
            _db = db;
        }

        public async Task<PagedResult<TimeLogDto>> GetLogsAsync(
            TimeLogQueryParams query, int page, int pageSize)
        {
            var q = _db.TimeLogs
                       .Include(l => l.Employee)
                       .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.EmpID))
                q = q.Where(l => l.EmpID == query.EmpID);

            if (query.Date.HasValue)
            {
                var day = query.Date.Value.Date;
                q = q.Where(l => l.Timestamp.Date == day);
            }

            if (!string.IsNullOrWhiteSpace(query.PunchType) &&
                Enum.TryParse<PunchType>(query.PunchType, true, out var pt))
            {
                q = q.Where(l => l.PunchType == pt);
            }

            var totalCount = await q.CountAsync();
            var items = await q
                .OrderByDescending(l => l.Timestamp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(l => ToDto(l))
                .ToListAsync();

            return new PagedResult<TimeLogDto>
            {
                Items      = items,
                TotalCount = totalCount,
                Page       = page,
                PageSize   = pageSize
            };
        }

        public async Task<IEnumerable<TimeLogDto>> GetLogsByEmployeeAsync(string empID)
        {
            return await _db.TimeLogs
                .Include(l => l.Employee)
                .Where(l => l.EmpID == empID)
                .OrderByDescending(l => l.Timestamp)
                .Select(l => ToDto(l))
                .ToListAsync();
        }

        public async Task<TimeLogDto?> GetLogByIdAsync(int id)
        {
            var log = await _db.TimeLogs
                .Include(l => l.Employee)
                .FirstOrDefaultAsync(l => l.Id == id);

            return log is null ? null : ToDto(log);
        }

        public async Task<TimeLogDto> PunchAsync(PunchRequest request)
        {
            var punchType = Enum.Parse<PunchType>(request.PunchType, ignoreCase: true);

            var log = new TimeLog
            {
                EmpID     = request.EmpID,
                PunchType = punchType,
                Timestamp = DateTime.UtcNow
            };

            _db.TimeLogs.Add(log);
            await _db.SaveChangesAsync();

            await _db.Entry(log).Reference(l => l.Employee).LoadAsync();
            return ToDto(log);
        }

        public async Task<bool> DeleteLogAsync(int id)
        {
            var log = await _db.TimeLogs.FindAsync(id);
            if (log is null) return false;

            _db.TimeLogs.Remove(log);
            await _db.SaveChangesAsync();
            return true;
        }

        private static TimeLogDto ToDto(TimeLog l) => new()
        {
            Id           = l.Id,
            EmpID        = l.EmpID,
            EmployeeName = l.Employee?.FullName ?? string.Empty,
            PunchType    = l.PunchType.ToString(),
            Timestamp    = l.FormattedTimestamp
        };
    }
}
