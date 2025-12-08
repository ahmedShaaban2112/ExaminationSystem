using ExaminationSystem.Models;
using ExaminationSystem.Models.Enums;

namespace ExaminationSystem.Dtos;

public class QuestionDto
{
    public string Header { get; set; } = string.Empty;
    public ICollection<ChoiceDto> Choices { get; set; } = [];
}

public class ChoiceDto
{
    public string Text { get; set; } = string.Empty;
}

public class QuestionForCreateDto
{
    public int CourseId { get; set; }
    public string Header { get; set; } = string.Empty;
    public ICollection<ChoiceForCreateDto> Choices { get; set; } = [];
}

public class QuestionForUpdateDto
{
    public int Id { set; get; }
    public string Header { get; set; } = string.Empty;
}

public class ChoiceForCreateDto
{
    public string Text { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
}

public class CreateExamDto
{
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public ExamType Type { get; set; }
    public int DurationInMintes { get; set; }
    public int InstructorId { get; set; }
    public int CourseId { get; set; }
}