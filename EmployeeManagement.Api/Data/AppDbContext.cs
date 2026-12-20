using EmployeeManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(e =>
        {
            e.Property(x => x.Email).HasMaxLength(200).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
        });

        // Seed data applied when the database is first created.
        modelBuilder.Entity<Employee>().HasData(
            new Employee
            {
                Id = 1, FirstName = "Asha", LastName = "Verma", Email = "asha.verma@example.com",
                Department = "Engineering", Role = "Senior Software Engineer", Salary = 95000m,
                DateOfJoining = new DateOnly(2021, 4, 12), IsActive = true
            },
            new Employee
            {
                Id = 2, FirstName = "Rohan", LastName = "Mehta", Email = "rohan.mehta@example.com",
                Department = "Human Resources", Role = "HR Manager", Salary = 72000m,
                DateOfJoining = new DateOnly(2019, 9, 2), IsActive = true
            },
            new Employee
            {
                Id = 3, FirstName = "Priya", LastName = "Nair", Email = "priya.nair@example.com",
                Department = "Finance", Role = "Financial Analyst", Salary = 68000m,
                DateOfJoining = new DateOnly(2023, 1, 16), IsActive = true
            });
    }
}
