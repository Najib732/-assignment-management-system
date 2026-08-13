using AssignmentManagment.Data;
using AssignmentManagment.DTO;
using AssignmentManagment.Interface;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagment.Repo;

public class SectionRepo : DbRepo, ISection
{
    public SectionRepo(ApplicationDbContext context, IMapper mapper) : base(context, mapper)
    {
    }

    public async Task<List<SectionDTO>> GetAsync()
    {
        var values = await _context.Sections.ToListAsync();
        return _mapper!.Map<List<SectionDTO>>(values);
    }

    public async Task<SectionDTO?> GetByIdAsync(int id)
    {
        var value = await _context.Sections.FindAsync(id);
        return value == null ? null : _mapper!.Map<SectionDTO>(value);
    }

    public async Task<SectionDTO?> SetSectionNameAsync(string name)
    {
        var section = new Section { Name = name };
        await _context.Sections.AddAsync(section);
        await _context.SaveChangesAsync();
        return _mapper!.Map<SectionDTO>(section);
    }

    public async Task<UpdateSectionDTO?> UpdateSectionNameAsync(UpdateSectionDTO dto)
    {
        var section = await _context.Sections.FindAsync(dto.Id);
        if (section == null) return null;

        section.Name = dto.Name;
        await _context.SaveChangesAsync();
        return _mapper!.Map<UpdateSectionDTO>(section);
    }

    public async Task<bool> DeleteSectionNameAsync(int id)
    {
        var section = await _context.Sections.FindAsync(id);
        if (section == null) return false;

        _context.Sections.Remove(section);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }
}
