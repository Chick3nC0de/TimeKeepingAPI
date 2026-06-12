using Microsoft.EntityFrameworkCore;
using TimeKeepingAPI.Models;

namespace TimeKeepingAPI.Data
{
    public class TimeKeepingContext : DbContext
    {
        public TimeKeepingContext(DbContextOptions<TimeKeepingContext> options)
            : base(options) { }

        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<TimeLog> TimeLogs => Set<TimeLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.EmpID);
                entity.Property(e => e.EmpID).HasMaxLength(10);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.AssignedHours).IsRequired().HasMaxLength(20);


                entity.HasData(
                    new Employee { EmpID = "2954", FullName = "Paul Santa Rosa",   AssignedHours = "08:00 - 17:00" },
                    new Employee { EmpID = "3361", FullName = "Inigo Baseleres",   AssignedHours = "09:00 - 18:00" },
                    new Employee { EmpID = "8167", FullName = "Matt Bitangcor",    AssignedHours = "22:00 - 07:00" },
                    new Employee { EmpID = "1174", FullName = "Alejo Alcantara",   AssignedHours = "06:00 - 15:00" },
                    new Employee { EmpID = "5041", FullName = "Neil Cabillo",      AssignedHours = "07:00 - 16:00" }
                );
            });


            modelBuilder.Entity<TimeLog>(entity =>
            {
                entity.HasKey(l => l.Id);
                entity.Property(l => l.PunchType)
                      .HasConversion<string>();

                entity.HasOne(l => l.Employee)
                      .WithMany(e => e.TimeLogs)
                      .HasForeignKey(l => l.EmpID)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(l => new { l.EmpID, l.Timestamp });
            });
        }
    }
}
