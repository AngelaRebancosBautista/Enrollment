using Enrollment.Data;
using Enrollment.Models;
using Microsoft.AspNetCore.Mvc;

namespace Enrollment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DepartmentsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Departments.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var item = _context.Departments.Find(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public IActionResult Create(Department department)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.Departments.Add(department);
            _context.SaveChanges();
            return Ok(department);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Department department)
        {
            var existing = _context.Departments.Find(id);
            if (existing == null) return NotFound();

            existing.Code = department.Code;
            existing.Name = department.Name;
            existing.Office = department.Office;

            _context.SaveChanges();
            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = _context.Departments.Find(id);
            if (item == null) return NotFound();

            _context.Departments.Remove(item);
            _context.SaveChanges();
            return Ok();
        }
    }
}

