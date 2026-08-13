using AssignmentManagment.Data;
using AssignmentManagment.DTO;
using AssignmentManagment.Interface;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagment.Repo;

public class ClassRepo : DbRepo, IClass
{
    public ClassRepo(ApplicationDbContext context, IMapper mapper) : base(context, mapper)
    {
        
    }

    public async Task<List<ClassDTO>> GetAsync()
    {
        var values = await _context.Class.ToListAsync();
        return _mapper!.Map<List<ClassDTO>>(values);
    }


    public async Task<ClassDTO?> GetByIdAsync(int id)
    {
        var value = await _context.Class.FindAsync(id);
        return value == null ? null : _mapper!.Map<ClassDTO>(value);
    }

    public async Task<bool> CheckDuplicateRepo(string name)
    {
        return await _context.Class
            .AnyAsync(x => x.Name == name);
    }
     
    public async Task<ClassDTO?> SetClassAsync(string name)
    {
        var classValue = new Class { Name = name };
        await _context.Class.AddAsync(classValue);
        await _context.SaveChangesAsync();
        return _mapper!.Map<ClassDTO>(classValue);
    }

    public async Task<UpdateClassDto?> UpdateClassAsync(UpdateClassDto dto)
    {
        var value = await _context.Class.FindAsync(dto.Id);
        if (value == null) return null;

        value.Name = dto.Name;
        await _context.SaveChangesAsync();
        return _mapper.Map<UpdateClassDto>(value);
    }

    public async Task<bool> DeleteClassAsync(int id)
    {
        var value = await _context.Class.FindAsync(id);
        if (value == null) return false;

        _context.Class.Remove(value);
        await _context.SaveChangesAsync();
        return true;
    }
}
