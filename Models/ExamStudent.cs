namespace ExaminationSystem.Models;

public class ExamStudent
{
    public int ExamId { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; } = new();
    public Exam Exam { get; set;} = new();
}
