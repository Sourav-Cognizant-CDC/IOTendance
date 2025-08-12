using DemoApplication.DTO;
using DemoApplication.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DemoApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {

        private readonly AttendanceDBContext _context;

        public EmployeeController(AttendanceDBContext context)
        {
            _context = context;
        }

//---------------------------------------- GET DETAILS OF ALL EMPLOYEES ---------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var employee = await _context.Employees.ToListAsync();
            return Ok(employee);
        }


//---------------------------------------- GET DETAILS OF EMPLOYEE BY ID ---------------------------------------------------


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            return Ok(employee);
        }

//----------------------------------------- ADD NEW EMPLOYEE ------------------------------------------------------------------ 


        [HttpPost("AddEmployee")]
        public async Task<IActionResult> AddEmployee([FromBody] EmployeeCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var employee = new Employee
            {
                Emp_Name = dto.Emp_Name,
                Department = dto.Department,
                Designation = dto.Designation,
                Email = dto.Email,
                Location = dto.Location,
                Shift = dto.Shift
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = employee.Emp_ID }, employee);
        }




        //----------------------------------------- UPDATE EXISTING EMPLOYEE ------------------------------------------------------------------ 


        [HttpPut("UpdateEmployee/{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmployeeUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
                return NotFound($"Employee with ID {id} not found.");

            // Update fields
            employee.Emp_Name = dto.Emp_Name;
            employee.Department = dto.Department;
            employee.Designation = dto.Designation;
            employee.Email = dto.Email;
            employee.Location = dto.Location;
            employee.Shift = dto.Shift;

            await _context.SaveChangesAsync();

            return NoContent(); // Or return Ok(employee) if you want to return updated data
        }



        //----------------------------------------- DELETE AN EMPLOYEE ------------------------------------------------------------------ 

        [HttpDelete("DeleteEmployee/{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return NoContent(); 
        }

    }
}
