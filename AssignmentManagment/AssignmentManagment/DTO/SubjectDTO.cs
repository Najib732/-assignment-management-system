namespace AssignmentManagment.DTO;

public class SubjectDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class UpdateSubjectDTO
{
    public int Id { get; set; }
    public string? Name { get; set; }
}
