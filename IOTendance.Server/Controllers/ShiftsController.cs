using DemoApplication.Models;
using DemoApplication.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DemoApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShiftsController : ControllerBase
    {
        private readonly AttendanceDBContext _context;
        private readonly ShiftEvaluator _evaluator;
        private readonly WarningService _warningService;

        public ShiftsController(
            AttendanceDBContext context,
            ShiftEvaluator evaluator,
            WarningService warningService)
        {
            _context = context;
            _evaluator = evaluator;
            _warningService = warningService;
        }

        //-------------------------------------------------GET SHIFTS BY EMPLOYEE ID---------------------------------------------------------------

        [HttpGet("employee/{empId}")]
        public async Task<IActionResult> GetById(int empId)
        {
            var records = await _context.ShiftRecords
                .Where(sr => sr.Emp_ID == empId)
                .OrderBy(sr => sr.Date)
                .ToListAsync();

            if (records == null || records.Count == 0)
            {
                return NotFound($"No shift records found for Emp_ID {empId}");
            }

            return Ok(new
            {
                Emp_ID = empId,
                Records = records
            });
        }

        //----------------------------GET SHIFTS BY DATE---------------------------------------------------------


        [HttpGet("EmployeeAttendance/{date}")]
        public async Task<IActionResult> GetByDate(DateTime date)
        {
            var records = await _context.ShiftRecords
                .Where(sr => sr.Date.Date == date.Date)
                .OrderBy(sr => sr.Emp_ID)
                .ToListAsync();

            if (records == null || records.Count == 0)
            {
                return NotFound($"No shift records found for date {date:yyyy-MM-dd}");
            }

            return Ok(new
            {
                Date = date.ToString("yyyy-MM-dd"),
                Records = records
            });
        }

        //----------------------------GET SHIFTS FOR EMPLOYEE FROM PAST 30 DAYS---------------------------------------------------------

        [HttpGet("employee/{empId}/recent")]
        public async Task<IActionResult> GetRecentShifts(int empId)
        {
            var thirtyDaysAgo = DateTime.Today.AddDays(-30);

            var records = await _context.ShiftRecords
                .Where(sr => sr.Emp_ID == empId && sr.Date.Date >= thirtyDaysAgo)
                .OrderByDescending(sr => sr.Date)
                .ToListAsync();

            if (records == null || records.Count == 0)
            {
                return NotFound($"No shift records found for Emp_ID {empId} in the past 30 days.");
            }

            return Ok(new
            {
                Emp_ID = empId,
                From = thirtyDaysAgo.ToString("yyyy-MM-dd"),
                To = DateTime.Today.ToString("yyyy-MM-dd"),
                Records = records
            });
        }


        //--------------------------------------- ADD SHIFTS FOR EMPLOYEE ------------------------------------------------------------------

        [HttpPost("AddShift")]
        public async Task<IActionResult> AddShift([FromBody] ShiftRecord shiftRecord)
        {
            if (shiftRecord == null)
            {
                return BadRequest("Shift record data is required.");
            }

            var breakDuration = TimeSpan.FromMinutes(30); // You can make this dynamic or configurable

            // Evaluate and assign status
            _warningService.HandleWarning(shiftRecord, breakDuration);

            await _context.ShiftRecords.AddAsync(shiftRecord);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { empId = shiftRecord.Emp_ID }, shiftRecord);
        }


        //------------------------------------ UPDATE SHIFT CHECK-OUT TIME ------------------------------------------------- 

        [HttpPut("UpdateShift/{id}")]
        public async Task<IActionResult> UpdateShift(int id, [FromBody] ShiftRecord shiftRecord)
        {
            if (shiftRecord == null || id != shiftRecord.ShiftRecord_ID)
            {
                return BadRequest("Invalid shift record data.");
            }

            var existingRecord = await _context.ShiftRecords.FindAsync(id);
            if (existingRecord == null)
            {
                return NotFound();
            }

            existingRecord.Shift = shiftRecord.Shift;
            existingRecord.Campus_Check_Out = shiftRecord.Campus_Check_Out;

            var breakDuration = TimeSpan.FromMinutes(30);
            _warningService.HandleWarning(existingRecord, breakDuration);

            _context.ShiftRecords.Update(existingRecord);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}
