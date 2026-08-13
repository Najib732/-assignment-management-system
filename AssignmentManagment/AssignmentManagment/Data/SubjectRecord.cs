namespace AssignmentManagment.Data;

public class SubjectRecord
{
    public int Id { get; set; }
    public int ClassId { get; set; }
    public int CourseId { get; set; }
    public int SubjectId { get; set; }
    public int AcademicYearId { get; set; }
    public int? TypeId { get; set; }
}