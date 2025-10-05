namespace ExaminationSystem.Models;

public class ExamQuestion
{
    public int Grade { get; set; }
    public int QuestionId { get; set; } 
    public int ExamId { get; set; }
    public Exam Exam { get; set; } = new();
    public Question Question { get; set; } = new();
}
