using AssignmentManagment.Data;
using AutoMapper;
using AssignmentManagment.DTO;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagment.Repo;

public class AssingmentRepo : DbRepo, IAssignmentRepo
{
    private readonly IWebHostEnvironment _env;

    public AssingmentRepo(ApplicationDbContext context, IMapper mapper, IWebHostEnvironment env) : base(context, mapper)
    {
        _env = env;
    }

    public async Task<List<AssignmentResponseDTO>> GetAsyncRepo()
    {
        var value = await _context.Assignments.ToListAsync();
        return _mapper.Map<List<AssignmentResponseDTO>>(value);
    }

    public async Task<AssignmentResponseDTO?> GetAsyncIdRepo(int id)
    {
        var value = await _context.Assignments.FindAsync(id);
        return value == null ? null : _mapper.Map<AssignmentResponseDTO>(value);
    }

    public async Task<AssignmentResponseDTO> SetAssignmentAsyncRepo(AssignmentDTO dto)
    {
        var filePath = await SaveFileAsync(dto.File);

            var value = new Assignment
        {
            TeacherId = dto.TeacherId,
            ClassId = dto.ClassId,
            SectionId = dto.SectionId,
            YearId = dto.YearId,
            Description = dto.Description,
            Title = dto.Title,
            FilePath = filePath,
            Mark = dto.Mark,
            Deadline = DateTime.SpecifyKind(dto.Deadline, DateTimeKind.Utc),
            CreatedAt = DateTime.UtcNow
        };

        await _context.Assignments.AddAsync(value);
        await _context.SaveChangesAsync();

        return _mapper.Map<AssignmentResponseDTO>(value);
    }

    public async Task<AssignmentResponseDTO> UpdateAssignmentAsyncDTO(UpdateAssignmentDTO dto)
    {
        var assignmentValue = await _context.Assignments.FindAsync(dto.Id);

        if (assignmentValue == null)
        {
            throw new KeyNotFoundException($"Assignment with Id {dto.Id} not found.");
        }

        assignmentValue.TeacherId = dto.TeacherId;
        assignmentValue.ClassId = dto.ClassId;
        assignmentValue.SectionId = dto.SectionId;
        assignmentValue.YearId = dto.YearId;
        assignmentValue.Description = dto.Description;
        assignmentValue.Title = dto.Title;
        assignmentValue.Mark = dto.Mark;
        assignmentValue.Deadline = DateTime.SpecifyKind(dto.Deadline, DateTimeKind.Utc);

        // নতুন file দিলে তবেই replace করব, নাহলে পুরোনোটা থাকবে
        if (dto.File != null)
        {
            DeleteFile(assignmentValue.FilePath);
            assignmentValue.FilePath = await SaveFileAsync(dto.File);
        }

        await _context.SaveChangesAsync();

        return _mapper.Map<AssignmentResponseDTO>(assignmentValue);
    }

    public async Task<bool> DeleteAssignmentAsync(int id)
    {
        var assignment = await _context.Assignments.FindAsync(id);

        if (assignment == null)
        {
            return false;
        }

        DeleteFile(assignment.FilePath);

        _context.Assignments.Remove(assignment);
        await _context.SaveChangesAsync();

        return true;
    }

    private async Task<string> SaveFileAsync(IFormFile file)
    {
        var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "assignments");
        Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
        var fullPath = Path.Combine(uploadsFolder, fileName);

        using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return $"/uploads/assignments/{fileName}";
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