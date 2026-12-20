using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.Dtos;
using EmployeeManagement.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Controllers;

[ApiController]
[Route("api/employees")]
[Produces("application/json")]
public class EmployeesController(AppDbContext db) : ControllerBase
{
    /// <summary>Lists employees, optionally filtered by department and/or a search term.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<EmployeeResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<EmployeeResponse>>> GetAll(
        [FromQuery] string? department,
        [FromQuery] string? search)
    {
        var query = db.Employees.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(department))
        {
            var dept = department.Trim().ToLower();
            query = query.Where(e => e.Department.ToLower() == dept);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(e =>
                e.FirstName.ToLower().Contains(term) ||
                e.LastName.ToLower().Contains(term) ||
                e.Email.ToLower().Contains(term) ||
                e.Role.ToLower().Contains(term));
        }

        var employees = await query.OrderBy(e => e.Id).ToListAsync();
        return Ok(employees.Select(EmployeeResponse.FromEntity));
    }

    /// <summary>Gets a single employee by id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EmployeeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeResponse>> GetById(int id)
    {
        var employee = await db.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        return employee is null ? NotFound() : Ok(EmployeeResponse.FromEntity(employee));
    }

    /// <summary>Creates a new employee.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(EmployeeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EmployeeResponse>> Create(EmployeeRequest request)
    {
        var employee = request.ToEntity();

        if (await db.Employees.AnyAsync(e => e.Email == employee.Email))
            return Problem(detail: $"An employee with email '{employee.Email}' already exists.", statusCode: StatusCodes.Status400BadRequest);

        db.Employees.Add(employee);
        await db.SaveChangesAsync();

        var response = EmployeeResponse.FromEntity(employee);
        return CreatedAtAction(nameof(GetById), new { id = employee.Id }, response);
    }

    /// <summary>Replaces an existing employee's details.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(EmployeeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeResponse>> Update(int id, EmployeeRequest request)
    {
        var employee = await db.Employees.FirstOrDefaultAsync(e => e.Id == id);
        if (employee is null)
            return NotFound();

        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Employees.AnyAsync(e => e.Id != id && e.Email == email))
            return Problem(detail: $"Another employee already uses email '{email}'.", statusCode: StatusCodes.Status400BadRequest);

        request.ApplyTo(employee);
        await db.SaveChangesAsync();

        return Ok(EmployeeResponse.FromEntity(employee));
    }

    /// <summary>Soft-deletes an employee by marking them inactive.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(EmployeeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeResponse>> Delete(int id)
    {
        var employee = await db.Employees.FirstOrDefaultAsync(e => e.Id == id);
        if (employee is null)
            return NotFound();

        employee.IsActive = false;
        await db.SaveChangesAsync();

        return Ok(EmployeeResponse.FromEntity(employee));
    }
}
