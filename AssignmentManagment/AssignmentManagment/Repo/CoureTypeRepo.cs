using AssignmentManagment.Data;
using AssignmentManagment.DTO;
using AssignmentManagment.Interface;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagment.Repo;

public class CoureTypeRepo : DbRepo, ICourseType
{
    public CoureTypeRepo(ApplicationDbContext context, IMapper mapper) : base(context, mapper)
    {
    }

    public async Task<List<CourseTypeDTO>> GetAsync()
    {
        var values = await _context.CourseTypes.ToListAsync();
        return _mapper!.Map<List<CourseTypeDTO>>(values);
    }

    public async Task<CourseTypeDTO?> GetByIdAsync(int id)
    {
        var value = await _context.CourseTypes.FindAsync(id);
        return value == null ? null : _mapper!.Map<CourseTypeDTO>(value);
    }

    public async Task<CourseTypeDTO?> SetCourseTypeAsync(string name)
    {
        var courseType = new CourseType { TypeName = name };
        await _context.CourseTypes.AddAsync(courseType);
        await _context.SaveChangesAsync();
        return _mapper!.Map<CourseTypeDTO>(courseType);
    }

    public async Task<UpdateCourseTypeDTO?> UpdateCourseTypeAsync(UpdateCourseTypeDTO dto)
    {
        var courseType = await _context.CourseTypes.FindAsync(dto.Id);
        if (courseType == null) return null;

        courseType.TypeName = dto.TypeName;
        await _context.SaveChangesAsync();
        return _mapper!.Map<UpdateCourseTypeDTO>(courseType);
    }

    public async Task<bool> DeleteCourseTypeAsync(int id)
    {
        var courseType = await _context.CourseTypes.FindAsync(id);
        if (courseType == null) return false;

        _context.CourseTypes.Remove(courseType);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }
}
