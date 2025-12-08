namespace ExaminationSystem.Models;

public class Student : BaseModel
{
    public string Name = string.Empty;  
    public int Age {  get; set; }   
    public ICollection<Student> Students { get; set; } = [];
    public ICollection<StudentAnswer> StudentAnswers { get;set; } = [];
}
