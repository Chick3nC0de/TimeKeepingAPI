using System.ComponentModel.DataAnnotations;

namespace TimeKeepingAPI.Models
{
    public class Employee
    {
        [Key]
        [StringLength(10)]
        public string EmpID { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string AssignedHours { get; set; } = string.Empty;

        public ICollection<TimeLog> TimeLogs { get; set; } = new List<TimeLog>();
    }
}
