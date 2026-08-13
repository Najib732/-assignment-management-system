using System.ComponentModel.DataAnnotations;

namespace AssignmentManagment.DTO;

public class SubjectRecordDTO
{
    public int Id { get; set; }
    
    [Required]
    public int ClassId { get; set; }
    
    [Required]
    public int CourseId { get; set; }
    
    [Required]
    public int SubjectId { get; set; }
    
    [Required]
    public int AcademicYearId { get; set; }
    
    public int? TypeId { get; set; }
}

public class UpdateSubjectRecordDTO
{
    [Required]
    public int? Id { get; set; }
    [Required]
    public int ClassId { get; set; }
    [Required]
    public int CourseId { get; set; }
    
    [Required]
    public int SubjectId { get; set; }
    public int AcademicYearId { get; set; }
    
    public int? TypeId { get; set; }
}

