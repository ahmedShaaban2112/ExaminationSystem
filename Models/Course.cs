namespace ExaminationSystem.Models;

public class Course : BaseModel
{
    public string Name { get; set; } = string.Empty;
    public int Hours { get; set; }
    public ICollection<Exam> Exams { get; set; } = [];
    public ICollection<Course> Courses { get; set; } = [];
}