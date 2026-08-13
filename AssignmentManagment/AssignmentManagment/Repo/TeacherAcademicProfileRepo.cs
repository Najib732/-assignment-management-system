using AssignmentManagment.Data;
using AssignmentManagment.DTO;
using AssignmentManagment.Interface;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagment.Repo;

public class TeacherAcademicProfileRepo : DbRepo, ITeacherAcademicProfile
{
    public TeacherAcademicProfileRepo(ApplicationDbContext context, IMapper mapper) : base(context, mapper)
    {
    }

    public async Task<List<TeacherAcademicProfileDTO>> GetAsync()
    {
        var value = await _context.TeacherAcademicProfiles.ToListAsync();
        return _mapper.Map<List<TeacherAcademicProfileDTO>>(value);
    }

    public async Task<TeacherAcademicProfileDTO?> GetByUserAndYearAsync(int userId, int academicYearId)
    {
        var entity = await _context.TeacherAcademicProfiles
            .FirstOrDefaultAsync(x => x.UserId == userId && x.AcademicYearId == academicYearId);

        return entity is null ? null : _mapper.Map<TeacherAcademicProfileDTO>(entity);
    }

    public async Task<TeacherAcademicProfileDTO?> CreateAsync(TeacherAcademicProfileDTO dto)
    {
        await CheckDuplicateAsync(dto.UserId, dto.ClassId, dto.SectionId, dto.AcademicYearId);

        var entity = _mapper.Map<TeacherAcademicProfile>(dto);
        await _context.TeacherAcademicProfiles.AddAsync(entity);
        await _context.SaveChangesAsync();

        return _mapper.Map<TeacherAcademicProfileDTO>(entity);
    }

    public async Task<UpdateTeacherAcademicProfileDTO?> UpdateAsync(UpdateTeacherAcademicProfileDTO dto)
    {
        if (!dto.Id.HasValue)
        {
            throw new ArgumentException("Id is required for update.", nameof(dto.Id));
        }

        var entity = await _context.TeacherAcademicProfiles.FindAsync(dto.Id.Value);
        if (entity is null)
        {
            throw new KeyNotFoundException($"TeacherAcademicProfile with Id {dto.Id} not found.");
        }

        await CheckDuplicateAsync(dto.UserId, dto.ClassId, dto.SectionId, dto.AcademicYearId, dto.Id.Value);

        entity.UserId = dto.UserId;
        entity.ClassId = dto.ClassId;
        entity.SectionId = dto.SectionId;
        entity.AcademicYearId = dto.AcademicYearId;

        await _context.SaveChangesAsync();
        return _mapper.Map<UpdateTeacherAcademicProfileDTO>(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.TeacherAcademicProfiles.FindAsync(id);
        if (entity is null)
        {
            throw new KeyNotFoundException($"TeacherAcademicProfile with Id {id} not found.");
        }

        _context.TeacherAcademicProfiles.Remove(entity);
        var affectedRows = await _context.SaveChangesAsync();
        return affectedRows > 0;
    }

    public async Task<bool> CheckDuplicateAsync(int userId, int classId, int sectionId, int academicYearId, int? excludeId = null)
    {
        var isDuplicate = await _context.TeacherAcademicProfiles.AnyAsync(x =>
            x.UserId == userId &&
            x.ClassId == classId &&
            x.SectionId == sectionId &&
            x.AcademicYearId == academicYearId &&
            (!excludeId.HasValue || x.Id != excludeId.Value));

        if (isDuplicate)
        {
            throw new ArgumentException("This teacher is already assigned to the same Class, Section, and Academic Year.");
        }

        return true;
    }
}