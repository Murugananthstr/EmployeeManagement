using System.ComponentModel.DataAnnotations;
using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.Dtos;

/// <summary>Payload for creating or updating an employee.</summary>
public class EmployeeRequest
{
    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Department { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Role { get; set; } = string.Empty;

    [Range(0, 10_000_000)]
    public decimal Salary { get; set; }

    public DateOnly DateOfJoining { get; set; }

    public bool IsActive { get; set; } = true;

    public Employee ToEntity() => new()
    {
        FirstName = FirstName.Trim(),
        LastName = LastName.Trim(),
        Email = Email.Trim().ToLowerInvariant(),
        Department = Department.Trim(),
        Role = Role.Trim(),
        Salary = Salary,
        DateOfJoining = DateOfJoining,
        IsActive = IsActive
    };

    public void ApplyTo(Employee employee)
    {
        employee.FirstName = FirstName.Trim();
        employee.LastName = LastName.Trim();
        employee.Email = Email.Trim().ToLowerInvariant();
        employee.Department = Department.Trim();
        employee.Role = Role.Trim();
        employee.Salary = Salary;
        employee.DateOfJoining = DateOfJoining;
        employee.IsActive = IsActive;
    }
}

/// <summary>Representation of an employee returned by the API.</summary>
public class EmployeeResponse
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public DateOnly DateOfJoining { get; set; }
    public bool IsActive { get; set; }

    public static EmployeeResponse FromEntity(Employee e) => new()
    {
        Id = e.Id,
        FirstName = e.FirstName,
        LastName = e.LastName,
        Email = e.Email,
        Department = e.Department,
        Role = e.Role,
        Salary = e.Salary,
        DateOfJoining = e.DateOfJoining,
        IsActive = e.IsActive
    };
}
