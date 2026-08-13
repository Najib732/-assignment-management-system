namespace AssignmentManagment.Data;


public class SubmissionAssignment
{
    public int Id { get; set; }
    public int AssignmentId { get; set; }
    public int StudentId { get; set; }
    public DateTime SubmissionTime { get; set; } = DateTime.UtcNow;
    public int StatusId { get; set; }
    public int Marks { get; set; }
    public string FilePath { get; set; } = string.Empty;

}