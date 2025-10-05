namespace ExaminationSystem.Models;

public class Choice : BaseModel
{
    public int QuestionId { get; set; }
    public string Text { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public ICollection<StudentAnswer> StudentAnswers { get; set; } = [];

}

