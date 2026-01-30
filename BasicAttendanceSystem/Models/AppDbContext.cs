using Microsoft.EntityFrameworkCore;

namespace BasicAttendanceSystem.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Attendance> Attendances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed initial data
            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    Id = 1,
                    Name = "Rahul Sharma",
                    Email = "rahul@company.com",
                    Department = "IT",
                    Phone = "9876543210",
                    JoinDate = DateTime.Now.AddYears(-1),
                    IsActive = true
                },
                new Employee
                {
                    Id = 2,
                    Name = "Priya Patel",
                    Email = "priya@company.com",
                    Department = "HR",
                    Phone = "9876543211",
                    JoinDate = DateTime.Now.AddMonths(-6),
                    IsActive = true
                },
                new Employee
                {
                    Id = 3,
                    Name = "Amit Kumar",
                    Email = "amit@company.com",
                    Department = "Finance",
                    Phone = "9876543212",
                    JoinDate = DateTime.Now.AddMonths(-3),
                    IsActive = true
                },
                new Employee
                {
                    Id = 4,
                    Name = "Sneha Gupta",
                    Email = "sneha@company.com",
                    Department = "Marketing",
                    Phone = "9876543213",
                    JoinDate = DateTime.Now.AddMonths(-1),
                    IsActive = true
                }
            );
        }
    }
}