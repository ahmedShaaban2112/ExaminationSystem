using ExaminationSystem.Data;
using ExaminationSystem.Dtos;
using ExaminationSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
public class QuestionsController : ControllerBase
{
    Context context;
    public QuestionsController()
    {
        context = new Context();
    }

    [HttpGet]
    public async Task<IEnumerable<QuestionDto>> GetAll()
    {
        var questions = await context.questions
            .Where(q => q.Deleted == false)
            .Select(q => new QuestionDto
            {
                Header = q.Header,
                Choices = q.Choices.Select(c => new ChoiceDto
                {
                    Text = c.Text
                }).ToList()
            }).ToListAsync();
         
        return questions;
    }

    [HttpPost]
    public async Task<bool> Add(QuestionForCreateDto createDto)
    {
        var Entity = new Question
        {
            CourseId = createDto.CourseId,
            Header = createDto.Header,
            Choices = createDto.Choices.Select(c => new Choice
            {
                Text = c.Text   
            }).ToList()
        };

        await context.AddAsync(Entity);
        context.SaveChanges();

        return true;
    }

    [HttpDelete]
    public async Task<bool> Delete(int id)
    {
        var question = await context.questions
            .AsTracking()
            .FirstOrDefaultAsync(q => q.Id == id);

        if (question == null)
            return false;

        question.Deleted = true;
        await context.SaveChangesAsync();

        return true;
    }


}
