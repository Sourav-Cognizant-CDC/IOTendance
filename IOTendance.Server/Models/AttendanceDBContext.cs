using Microsoft.EntityFrameworkCore;

namespace DemoApplication.Models
{
    public class AttendanceDBContext : DbContext
    {
        public AttendanceDBContext(DbContextOptions<AttendanceDBContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeeAuthDetails> AuthDetails { get; set; }
        public DbSet<ShiftRecord> ShiftRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
          // Unique constraint on Emp_ID and Date in ShiftRecord
            modelBuilder.Entity<ShiftRecord>()
                .HasIndex(sr => new { sr.Emp_ID, sr.Date })
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }


    }
}
