
using ExaminationSystem.Models.Enums;

namespace ExaminationSystem.Models;

public class Exam : BaseModel
{
    public string Name { get; set; } =string.Empty;
    public DateTime Date { get; set; }
    public ExamType Type { get; set; }
    public int DurationInMintes { get; set; }
    public int InstructorId { get; set; }   
    public int CourseId { get; set; }   
    public Course Course { get; set; } = new();
    public Instructor Instructor { get; set; } = new();
    public ICollection<Student> students { get; set; } = [];
    public ICollection<Question> questions { get; set; } = [];
    public ICollection<StudentAnswer> StudentAnswers { get; set; } = [];

}
