using Enrollment.Data;
using Enrollment.Models;
using Microsoft.AspNetCore.Mvc;

namespace Enrollment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EnrollmentsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/enrollments
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Enrollments.ToList());
        }

        // GET: api/enrollments/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var item = _context.Enrollments.Find(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        // GET: api/enrollments/byStudent/{studentId}
        [HttpGet("byStudent/{studentId}")]
        public IActionResult GetByStudent(int studentId)
        {
            var list = _context.Enrollments
                .Where(e => e.StudentId == studentId)
                .ToList();

            return Ok(list);
        }

        // POST: api/enrollments
        [HttpPost]
        public IActionResult Create(Models.Enrollment enrollment)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.Enrollments.Add(enrollment);
            _context.SaveChanges();
            return Ok(enrollment);
        }

        // PUT: api/enrollments/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, Models.Enrollment enrollment)
        {
            var existing = _context.Enrollments.Find(id);
            if (existing == null) return NotFound();

            existing.StudentId = enrollment.StudentId;
            existing.CourseId = enrollment.CourseId;
            existing.Semester = enrollment.Semester;
            existing.Grade = enrollment.Grade;

            _context.SaveChanges();
            return Ok(existing);
        }

        // DELETE: api/enrollments/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = _context.Enrollments.Find(id);
            if (item == null) return NotFound();

            _context.Enrollments.Remove(item);
            _context.SaveChanges();
            return Ok();
        }
    }
}