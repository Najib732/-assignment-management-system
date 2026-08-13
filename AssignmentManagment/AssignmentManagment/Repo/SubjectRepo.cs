using AssignmentManagment.Data;
using AssignmentManagment.DTO;
using AssignmentManagment.Interface;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagment.Repo;

public class SubjectRepo : DbRepo, ISubject
{
    public SubjectRepo(ApplicationDbContext context, IMapper mapper) : base(context, mapper)
    {
    }

    public async Task<List<SubjectDTO>> GetAsync()
    {
        var values = await _context.Subjects.ToListAsync();
        return _mapper!.Map<List<SubjectDTO>>(values);
    }

    public async Task<SubjectDTO?> GetByIdAsync(int id)
    {
        var value = await _context.Subjects.FindAsync(id);
        return value == null ? null : _mapper!.Map<SubjectDTO>(value);
    }

    public async Task<SubjectDTO?> SetSubjectAsync(string name)
    {
        var subject = new Subject
        {
            Name = name
        };

        await _context.Subjects.AddAsync(subject);
        await _context.SaveChangesAsync();
        return _mapper!.Map<SubjectDTO>(subject);
    }

    public async Task<UpdateSubjectDTO?> UpdateCourseAsync(UpdateSubjectDTO dto)
    {
        var subject = await _context.Subjects.FindAsync(dto.Id);
        if (subject == null) return null;

        if (!string.IsNullOrEmpty(dto.Name))
            subject.Name = dto.Name;

        await _context.SaveChangesAsync();
        return _mapper!.Map<UpdateSubjectDTO>(subject);
    }

    public async Task<bool> DeleteCourseAsync(int id)
    {
        var subject = await _context.Subjects.FindAsync(id);
        if (subject == null) return false;

        _context.Subjects.Remove(subject);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }
}
