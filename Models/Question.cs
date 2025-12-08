using ExaminationSystem.Models.Enums;

namespace ExaminationSystem.Models;

public class Question : BaseModel
{
    public string Header { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public QuestionLevel Level { get; set; }
    public int InstructorId { get; set; }
    public Course Course { get; set; } = new();
    public Instructor Instructor { get; set; } = new();
    public ICollection<Exam> Exams { get; set; } = [];
    public ICollection<StudentAnswer> StudentAnswers { get; set; } = [];
    public ICollection<Choice> Choices { get; set; } = [];

}

