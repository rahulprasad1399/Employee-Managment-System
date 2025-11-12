using Employee_Managment_System.Data;
using Employee_Managment_System.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee_Managment_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;
        public EmployeeController(AppDbContext context)
        { 
            _context = context;
        }
        [HttpGet] 
        public IActionResult Get()
        {
            //_context.Employees.ToList()
            return Ok(_context.Employees.ToList());
        }

        [HttpPost]
        public async Task<IActionResult> AddEmployee([FromBody] Employee model)
        {
            await _context.Employees.AddAsync(model);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee([FromRoute] int id, [FromBody] Employee model)
        {
            var employee = await _context.Employees.FindAsync(id);
            await _context.Employees.AddAsync(model);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
