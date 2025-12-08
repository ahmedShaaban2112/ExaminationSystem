using ExaminationSystem.Models;
using ExaminationSystem.Repositories;
using ExaminationSystem.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PredicateExtensions;
using System.Linq.Expressions;

namespace ExaminationSystem.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        CourseRepository _repository;
        private readonly ILogger<CoursesController> _logger;
        private readonly RabbitMqPublisherService _publisher;

        public CoursesController( ILogger<CoursesController> logger , RabbitMqPublisherService publisher)
        {
            _repository = new CourseRepository();
            _logger = logger;
            _publisher = publisher;
        }

        [HttpPost]
        public async Task<bool> AddCourse(Course course)
        {
            await _repository.AddAsync(course);
            await _repository.SaveAsync();
            return true;
        }

        [HttpPost]
        public async Task<ActionResult<string>> SentMessage(string message)
        {
            await _publisher.SentMessage(message);
            return Ok("Message Sent Success");
        }

        [HttpGet]
        public async Task<IEnumerable<Course>> GetAll()
        {
            _logger.LogInformation("Get All User is Fired");
            _logger.LogWarning("Get All User is Fired");
            _logger.LogError("Get All User is Fired");
            _logger.LogCritical("Get All User is Fired");

            return await _repository.GetAll().ToListAsync();
        }
        [HttpGet]
        public async Task<IEnumerable<Course>> Get(int? id, string? Name, int? hours)
        {
            var expression = BuilderPredicate(id, Name, hours);
            return await _repository.Get(expression).ToListAsync();
        }

        [HttpDelete]
        public async Task<bool> Delete(int id) 
        {
             await _repository.DeleteAsync(id);
             await _repository.SaveAsync();
             return true;
        }

        private Expression<Func<Course, bool>> BuilderPredicate(int? id, string? Name, int? hours) 
        {
            var predicate = PredicateExtensions.PredicateExtensions.Begin<Course>(true);

            if (id.HasValue)
                predicate = predicate.And(c => c.Id == id.Value);

            if (!string.IsNullOrEmpty(Name))
                predicate = predicate.And(c => c.Name.Contains(Name)); 

            if (hours.HasValue)
                predicate = predicate.And(c => c.Hours == hours.Value); 

            return predicate;
        }
    }
}
