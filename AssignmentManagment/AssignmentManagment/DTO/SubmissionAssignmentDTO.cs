using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AssignmentManagment.DTO;

public class SubmissionAssignmentDTO
{
    [Required]
    public int AssignmentId { get; set; }
    [Required]
    public int StudentId { get; set; }
    [Required]
    public IFormFile File { get; set; } = null!;
    public int StatusId { get; set; }
}

public class UpdateSubmissionAssignmentDTO
{
    [Required]
    public int Id { get; set; }
    [Required]
    public int AssignmentId { get; set; }
    [Required]
    public int StudentId { get; set; }

    // resubmit এ file optional - না দিলে আগের file ই থাকবে
    public IFormFile? File { get; set; }

    [Required]
    public int StatusId { get; set; }
    [Required]
    public int Marks { get; set; }
}

// Response এ ব্যবহারের জন্য - FilePath string হিসেবে ফেরত যাবে
public class SubmissionAssignmentResponseDTO
{
    public int Id { get; set; }
    public int AssignmentId { get; set; }
    public int StudentId { get; set; }
    public DateTime SubmissionTime { get; set; }
    public int StatusId { get; set; }
    public int Marks { get; set; }
    public string FilePath { get; set; } = string.Empty;
}