using AssignmentManagment.Data;
using AssignmentManagment.DTO;
using AssignmentManagment.Interface;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagment.Repo;

public class CourseRepo : DbRepo, ICourse
{
    public CourseRepo(ApplicationDbContext context, IMapper mapper) : base(context, mapper)
    {
    }

    public async Task<List<CourseDTO>> GetAsync()
    {
        var values = await _context.Courses.ToListAsync();
        return _mapper!.Map<List<CourseDTO>>(values);
    }

    public async Task<CourseDTO?> GetByIdAsync(int id)
    {
        var value = await _context.Courses.FindAsync(id);
        return value == null ? null : _mapper!.Map<CourseDTO>(value);
    }

    public async Task<CourseDTO?> SetCourseAsync(string name)
    {
        var course = new Course { Name = name };
        await _context.Courses.AddAsync(course);
        await _context.SaveChangesAsync();
        return _mapper!.Map<CourseDTO>(course);
    }

    public async Task<UpdateCourseDTO?> UpdateCourseAsync(UpdateCourseDTO dto)
    {
        var course = await _context.Courses.FindAsync(dto.Id);
        if (course == null) return null;

        course.Name = dto.Name;
        await _context.SaveChangesAsync();
        return _mapper!.Map<UpdateCourseDTO>(course);
    }

    public async Task<bool> DeleteCourseAsync(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null) return false;

       _context.Courses.Remove(course);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }
}
