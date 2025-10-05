namespace ExaminationSystem.Models;

public class StudentAnswer
{
    public int ExamId { get; set; }
    public int StudentId { get; set; }
    public int QuestionId { get; set; }
    public int ChoiceId { get; set; }
    public Student Student { get; set; } = new();
    public Question Question { get; set; } = new();
    public Choice Choice { get; set; } = new();
    public Exam Exam { get; set; } = new();
}