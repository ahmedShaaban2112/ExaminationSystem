namespace ExaminationSystem.Models;

public class Question : BaseModel
{
    public int CourseId { get; set; }
    public string Header { get; set; } = string.Empty;
    public ICollection<Choice> Choices { get; set; } = [];

}

