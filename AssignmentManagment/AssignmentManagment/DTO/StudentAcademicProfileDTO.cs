namespace AssignmentManagment.DTO;

public class StudentAcademicProfileDTO
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ClassId { get; set; }
    public int SectionId { get; set; }
    public int AcademicYearId { get; set; }
}

public class UpdateStudentAcademicProfileDTO
{
    public int? Id { get; set; }
    public int UserId { get; set; }
    public int ClassId { get; set; }
    public int SectionId { get; set; }
    public int AcademicYearId { get; set; }
}