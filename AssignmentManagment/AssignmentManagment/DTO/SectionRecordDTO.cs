namespace AssignmentManagment.DTO;

public class SectionRecordDTO
{
    public int Id { get; set; }
    public int SectionId { get; set; }
    public int ClassId { get; set; }
    public int AcademicYearId { get; set; }
}

public class UpdateSectionRecordDTO
{
    public int Id { get; set; }
    public int? SectionId { get; set; }
    public int? ClassId { get; set; }
    public int? AcademicYearId { get; set; }
}
