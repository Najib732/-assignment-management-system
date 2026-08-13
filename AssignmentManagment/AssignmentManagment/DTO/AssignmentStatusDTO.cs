namespace AssignmentManagment.DTO;

using System.ComponentModel.DataAnnotations;

public class AssignmentStatusDTO
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;
}

public class UpdateAssignmentStatusDTO
{
    [Required]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;
}