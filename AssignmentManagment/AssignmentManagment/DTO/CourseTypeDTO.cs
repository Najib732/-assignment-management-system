namespace AssignmentManagment.DTO;

public class CourseTypeDTO
{
    public int Id { get; set; }
    public string TypeName { get; set; } = string.Empty;
}

public class UpdateCourseTypeDTO
{
    public int Id { get; set; }
    public string TypeName { get; set; } = string.Empty;
}
