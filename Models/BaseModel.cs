using System.Data;

namespace ExaminationSystem.Models;

public class BaseModel
{
    public int Id { get; set; }
    public bool Deleted { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

