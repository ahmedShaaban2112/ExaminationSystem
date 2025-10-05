using ExaminationSystem.Data;
using ExaminationSystem.Dtos;
using ExaminationSystem.Models;
using ExaminationSystem.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
public class QuestionsController : ControllerBase
{
    private readonly QuestionRepository _repository;

    public QuestionsController(QuestionRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IEnumerable<QuestionDto>> GetAll()
    {
        var questions = await _repository.GetAll()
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
            Header = createDto.Header,
            Choices = createDto.Choices.Select(c => new Choice
            {
                Text = c.Text
            }).ToList()
        };

        await _repository.AddAsync(Entity);
        await _repository.SaveAsync();

        return true;
    }

    [HttpDelete]
    public async Task<bool> Delete(int id)
    {
        await _repository.DeleteAsync(id);
        await _repository.SaveAsync();

        return true;
    }

    [HttpPut]
    public async Task<bool> Update(QuestionForUpdateDto Dto)
    {
        bool exists = await _repository.ExistsAsync(Dto.Id);
        if (!exists)
            return false;
            
        Question question = new Question
        {
            Id = Dto.Id,
            Header = Dto.Header
        };

        _repository.UpdateInclude(question, q => q.Header);
        await _repository.SaveAsync();

        return true;
    }


}
