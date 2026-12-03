using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.DTOs;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly CompanyContext _context;

        public EmployeesController(CompanyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployees()
        {
            var employees = await _context.Employees
                .AsNoTracking()
                .Include(e => e.Deparment)
                .Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Email = e.Email,
                    Salary = e.Salary,
                    DepartmentId = e.DeparmentId,
                    DepartmentName = e.Deparment != null ? e.Deparment.Name : null
                })
                .ToListAsync();

            return Ok(employees);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmployeeDto>> GetEmployee(int id)
        {
            var employee = await _context.Employees
                .AsNoTracking()
                .Include(e => e.Deparment)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee is null)
            {
                return NotFound(new { message = $"Employee with ID {id} was not found." });
            }

            return Ok(ToDto(employee, employee.Deparment?.Name));
        }

        [HttpGet("department/{departmentId:int}")]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployeesByDepartment(int departmentId)
        {
            var departmentExists = await _context.Departments.AnyAsync(d => d.Id == departmentId);
            if (!departmentExists)
            {
                return NotFound(new { message = $"Department with ID {departmentId} was not found." });
            }

            var employees = await _context.Employees
                .AsNoTracking()
                .Include(e => e.Deparment)
                .Where(e => e.DeparmentId == departmentId)
                .Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Email = e.Email,
                    Salary = e.Salary,
                    DepartmentId = e.DeparmentId,
                    DepartmentName = e.Deparment != null ? e.Deparment.Name : null
                })
                .ToListAsync();

            return Ok(employees);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<EmployeeDto>> CreateEmployee([FromBody] CreateEmployeeDto dto)
        {
            var department = await _context.Departments.FindAsync(dto.DepartmentId);
            if (department is null)
            {
                return BadRequest(new { message = $"Department with ID {dto.DepartmentId} does not exist." });
            }

            if (await _context.Employees.AnyAsync(e => e.Email == dto.Email))
            {
                return BadRequest(new { message = $"An employee with email '{dto.Email}' already exists." });
            }

            var employee = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                Salary = dto.Salary,
                DeparmentId = dto.DepartmentId
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            var result = ToDto(employee, department.Name);
            return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, result);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] UpdateEmployeeDto dto)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee is null)
            {
                return NotFound(new { message = $"Employee with ID {id} was not found." });
            }

            var departmentExists = await _context.Departments.AnyAsync(d => d.Id == dto.DepartmentId);
            if (!departmentExists)
            {
                return BadRequest(new { message = $"Department with ID {dto.DepartmentId} does not exist." });
            }

            if (await _context.Employees.AnyAsync(e => e.Email == dto.Email && e.Id != id))
            {
                return BadRequest(new { message = $"An employee with email '{dto.Email}' already exists." });
            }

            employee.Name = dto.Name;
            employee.Email = dto.Email;
            employee.Salary = dto.Salary;
            employee.DeparmentId = dto.DepartmentId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee is null)
            {
                return NotFound(new { message = $"Employee with ID {id} was not found." });
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private static EmployeeDto ToDto(Employee employee, string? departmentName) => new()
        {
            Id = employee.Id,
            Name = employee.Name,
            Email = employee.Email,
            Salary = employee.Salary,
            DepartmentId = employee.DeparmentId,
            DepartmentName = departmentName
        };
    }
}
