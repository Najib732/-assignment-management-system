using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AssignmentManagment.DTO;

public class AssignmentDTO
{
    [Required]
    public int TeacherId { get; set; }
    [Required]
    public int ClassId { get; set; }
    [Required]
    public int SectionId { get; set; }
    [Required]
    public int YearId { get; set; }

    public string? Description { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public IFormFile File { get; set; } = null!;

    [Required]
    public int Mark { get; set; }

    [Required]
    public DateTime Deadline { get; set; }
}

public class UpdateAssignmentDTO
{
    [Required]
    public int Id { get; set; }
    [Required]
    public int TeacherId { get; set; }
    [Required]
    public int ClassId { get; set; }
    [Required]
    public int SectionId { get; set; }
    [Required]
    public int YearId { get; set; }

    public string? Description { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    // Update এ file optional - না দিলে পুরনো file path ই থাকবে
    public IFormFile? File { get; set; }

    [Required]
    public int Mark { get; set; }
    [Required]
    public DateTime Deadline { get; set; }
}

// Response এ ব্যবহারের জন্য - client কে FilePath (string URL) হিসেবে ফেরত দিতে
public class AssignmentResponseDTO
{
    public int Id { get; set; }
    public int TeacherId { get; set; }
    public int ClassId { get; set; }
    public int SectionId { get; set; }
    public int YearId { get; set; }
    public string? Description { get; set; }
    public string Title { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public int Mark { get; set; }
    public DateTime Deadline { get; set; }
    public DateTime CreatedAt { get; set; }
}