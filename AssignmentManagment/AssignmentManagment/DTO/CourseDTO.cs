namespace AssignmentManagment.DTO;

public class CourseDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class UpdateCourseDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
