namespace ExaminationSystem.Models;

public class Instructor : BaseModel
{
    public string Name = string.Empty;
    public int Age { get; set; }
    public ICollection<Exam> Exams { get; set; } = [];
    public ICollection<Question> Questions { get; set; } = [];
}
