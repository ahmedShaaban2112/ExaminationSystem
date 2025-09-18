using ExaminationSystem.Models;
using ExaminationSystem.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        CourseRepository repository;
        public CoursesController()
        {
            repository = new CourseRepository();
        }

        [HttpPost]
        public async Task<bool> AddCourse(Course course)
        {
            await repository.AddAsync(course);
            await repository.SaveAsync();
            return true;
        }

        [HttpGet]
        public async Task<IEnumerable<Course>> GetAll()
        {
            return await repository.GetAll().ToListAsync();
        }

        [HttpDelete]
        public async Task<bool> Delete(int id) 
        {
             await repository.DeleteAsync(id);
             await repository.SaveAsync();
             return true;
        }
    }
}
