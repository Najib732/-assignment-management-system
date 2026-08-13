using AssignmentManagment.Data;
using AssignmentManagment.DTO;
using AssignmentManagment.Interface;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagment.Repo;

public class StudentAcademicProfileRepo : DbRepo, IStudentAcademicProfile
{
    public StudentAcademicProfileRepo(ApplicationDbContext context, IMapper mapper) : base(context, mapper)
    {
    }

    public async Task<List<StudentAcademicProfileDTO>> GetAsync()
    {
        var value = await _context.StudentAcademicProfiles.ToListAsync();
        return _mapper.Map<List<StudentAcademicProfileDTO>>(value);
    }

    public async Task<StudentAcademicProfileDTO?> GetByUserAndYearAsync(int userId, int academicYearId)
    {
        var entity = await _context.StudentAcademicProfiles
            .FirstOrDefaultAsync(x => x.UserId == userId && x.AcademicYearId == academicYearId);

        return entity is null ? null : _mapper.Map<StudentAcademicProfileDTO>(entity);
    }

    public async Task<StudentAcademicProfileDTO?> CreateAsync(StudentAcademicProfileDTO dto)
    {
       await CheckDuplicateAsync(dto.UserId, dto.ClassId, dto.SectionId, dto.AcademicYearId);

        var entity = _mapper.Map<StudentAcademicProfile>(dto);
        await _context.StudentAcademicProfiles.AddAsync(entity);
        await _context.SaveChangesAsync();

        return _mapper.Map<StudentAcademicProfileDTO>(entity);
    }

    public async Task<UpdateStudentAcademicProfileDTO?> UpdateAsync(UpdateStudentAcademicProfileDTO dto)
    {
        if (!dto.Id.HasValue)
        {
            throw new ArgumentException("Id is required for update.", nameof(dto.Id));
        }

        var entity = await _context.StudentAcademicProfiles.FindAsync(dto.Id.Value);
        if (entity is null)
        {
            throw new KeyNotFoundException($"StudentAcademicProfile with Id {dto.Id} not found.");
        }

        await CheckDuplicateAsync(dto.ClassId, dto.SectionId, dto.AcademicYearId, dto.Id.Value);

        entity.UserId = dto.UserId;
        entity.ClassId = dto.ClassId;
        entity.SectionId = dto.SectionId;
        entity.AcademicYearId = dto.AcademicYearId;

        await _context.SaveChangesAsync();
        return _mapper.Map<UpdateStudentAcademicProfileDTO>(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.StudentAcademicProfiles.FindAsync(id);
        if (entity is null)
        {
            throw new KeyNotFoundException($"StudentAcademicProfile with Id {id} not found.");
        }

        _context.StudentAcademicProfiles.Remove(entity);
        var affectedRows = await _context.SaveChangesAsync();
        return affectedRows > 0;
    }

  public async Task<bool> CheckDuplicateAsync(int studentId, int classId, int sectionId, int academicYearId, int? excludeId = null)
{
    var isDuplicate = await _context.StudentAcademicProfiles.AnyAsync(x =>
        x.UserId == studentId &&
        x.ClassId == classId &&
        x.SectionId == sectionId &&
        x.AcademicYearId == academicYearId &&
        (!excludeId.HasValue || x.Id != excludeId.Value));

    if (isDuplicate)
    {
        throw new ArgumentException("This student already has a profile for the same Class, Section, and Academic Year.");
    }

    return true;
}
}