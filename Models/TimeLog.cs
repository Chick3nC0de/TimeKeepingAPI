using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TimeKeepingAPI.Models
{
    public enum PunchType { IN, OUT }

    public class TimeLog
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string EmpID { get; set; } = string.Empty;

        [ForeignKey("EmpID")]
        public Employee? Employee { get; set; }

        [Required]
        public PunchType PunchType { get; set; }

        [Required]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public string FormattedTimestamp => Timestamp.ToString("yyyy-MM-dd HH:mm:ss");
    }
}
