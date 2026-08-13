using AssignmentManagment.Data;
using AutoMapper;
using AssignmentManagment.DTO;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagment.Repo;

public class SubmissionAssignmentRepo : DbRepo, ISubmissionAssignmentRepo
{
    private readonly IWebHostEnvironment _env;

    public SubmissionAssignmentRepo(ApplicationDbContext context, IMapper mapper, IWebHostEnvironment env) : base(context, mapper)
    {
        _env = env;
    }

    public async Task<List<SubmissionAssignmentResponseDTO>> GetAsyncRepo()
    {
        var value = await _context.SubmissionAssignments.ToListAsync();
        return _mapper.Map<List<SubmissionAssignmentResponseDTO>>(value);
    }

    public async Task<SubmissionAssignmentResponseDTO?> GetAsyncIdRepo(int id)
    {
        var value = await _context.SubmissionAssignments.FindAsync(id);
        return value == null ? null : _mapper.Map<SubmissionAssignmentResponseDTO>(value);
    }

    public async Task<List<SubmissionAssignmentResponseDTO>> GetByStudentIdAsync(int studentId)
    {
        var value = await _context.SubmissionAssignments.Where(s => s.StudentId == studentId).ToListAsync();
        return _mapper.Map<List<SubmissionAssignmentResponseDTO>>(value);
    }

    public async Task<SubmissionAssignmentResponseDTO> SetSubmissionAssignmentAsyncRepo(SubmissionAssignmentDTO dto)
    {
        // Prevent multiple submissions by the same student for the same assignment
        var exists = await _context.SubmissionAssignments
            .AnyAsync(s => s.AssignmentId == dto.AssignmentId && s.StudentId == dto.StudentId);

        if (exists)
            throw new InvalidOperationException("Student has already submitted for this assignment.");

        var filePath = await SaveFileAsync(dto.File);

        var value = new SubmissionAssignment
        {
            AssignmentId = dto.AssignmentId,
            StudentId = dto.StudentId,
            StatusId = dto.StatusId,
            FilePath = filePath,
            SubmissionTime = DateTime.UtcNow
        };

        await _context.SubmissionAssignments.AddAsync(value);
        await _context.SaveChangesAsync();

        return _mapper.Map<SubmissionAssignmentResponseDTO>(value);
    }

    public async Task<SubmissionAssignmentResponseDTO> UpdateSubmissionAssignmentAsyncRepo(UpdateSubmissionAssignmentDTO dto)
    {
        var submissionValue = await _context.SubmissionAssignments.FindAsync(dto.Id);

        if (submissionValue == null)
        {
            throw new KeyNotFoundException($"SubmissionAssignment with Id {dto.Id} not found.");
        }

        // Previously prevented edits when status was "Confirmed"; check removed to allow edits.

        submissionValue.AssignmentId = dto.AssignmentId;
        submissionValue.StudentId = dto.StudentId;
        submissionValue.StatusId = dto.StatusId;
        submissionValue.Marks = dto.Marks;

        if (dto.File != null)
        {
            DeleteFile(submissionValue.FilePath);
            submissionValue.FilePath = await SaveFileAsync(dto.File);
            submissionValue.SubmissionTime = DateTime.UtcNow; // re-submit করলে সময়ও update
        }

        await _context.SaveChangesAsync();

        return _mapper.Map<SubmissionAssignmentResponseDTO>(submissionValue);
    }

    public async Task<bool> DeleteSubmissionAssignmentAsync(int id)
    {
        var submission = await _context.SubmissionAssignments.FindAsync(id);

        if (submission == null)
        {
            return false;
        }

        DeleteFile(submission.FilePath);

        _context.SubmissionAssignments.Remove(submission);
        await _context.SaveChangesAsync();

        return true;
    }

    private async Task<string> SaveFileAsync(IFormFile file)
    {
        var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "submissions");
        Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
        var fullPath = Path.Combine(uploadsFolder, fileName);

        using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return $"/uploads/submissions/{fileName}";
    }

    private void DeleteFile(string relativePath)
    {
        if (string.IsNullOrEmpty(relativePath))
        {
            return;
        }

        var fullPath = Path.Combine(_env.WebRootPath, relativePath.TrimStart('/'));

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }
}