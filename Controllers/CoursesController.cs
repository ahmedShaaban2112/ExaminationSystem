using ExaminationSystem.Data;
using ExaminationSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        Context context;
        public CoursesController()
        {
            context = new Context();
        }

        [HttpPost]
        public bool AddCourse(Course course)
        {
            context.Add(course);
            context.SaveChanges();
            return true;
        }

        [HttpGet]
        public async Task<IEnumerable<Course>> GetAll()
        {
            return await context.courses
                .Where(c => c.Deleted == false)
                .ToListAsync();
        }

        [HttpDelete]
        public async Task<bool> Delete(int id) 
        {
            var course = await context.courses
                .AsTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course != null) { 
                course.Deleted = true;  
                context.SaveChanges();

                return true;
            }

            throw new Exception($"Course Not Found With Id : {id}");
        }
    }
}
