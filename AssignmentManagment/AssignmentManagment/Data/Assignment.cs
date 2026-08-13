namespace AssignmentManagment.Data;


public class Assignment
{
    public int Id { get; set; }
    public int TeacherId { get; set; }
    public int ClassId { get; set; }
    public int SectionId { get; set; }
    public int YearId { get; set; }
    public string? Description { get; set; }
    public string Title { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public int Mark { get; set; }
    public DateTime Deadline { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}


