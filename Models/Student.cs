namespace ExaminationSystem.Models;

public class Student : BaseModel
{
    public ICollection<Student> Students { get; set; } = [];
    public ICollection<StudentAnswer> StudentAnswers { get;set; } = [];
}
