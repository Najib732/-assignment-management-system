using AssignmentManagment.Data;
using AssignmentManagment.DTO;
using AssignmentManagment.Interface;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagment.Repo;

public class SubjectRecordRepo : DbRepo, ISubjectRecord
{
    public SubjectRecordRepo(ApplicationDbContext context, IMapper mapper) : base(context, mapper)
    {
    }

    public async Task<List<SubjectRecordDTO>> GetAsyncRepo()
    {
        var value = await _context.SubjectRecords.ToListAsync();
        return _mapper!.Map<List<SubjectRecordDTO>>(value);
    }

    public async Task<SubjectRecordDTO?> GetByIdAsyncRepo(int id)
    {
        var entity = await _context.SubjectRecords.FindAsync(id);
        return entity is null ? null : _mapper.Map<SubjectRecordDTO>(entity);
    }

    public async Task<SubjectRecordDTO?> SetAcademicYearAsyncRepo(SubjectRecordDTO dto)
    {
        var entity = _mapper.Map<SubjectRecord>(dto);
        await _context.SubjectRecords.AddAsync(entity);
        await _context.SaveChangesAsync();
        return _mapper.Map<SubjectRecordDTO>(entity); 
    }

    public async Task<UpdateAcademicYearDTO?> UpdateAcademicYearAsyncRepo(UpdateSubjectRecordDTO dto)
    {
        if (!dto.Id.HasValue)
        {
            throw new ArgumentException("Id is required for update.", nameof(dto.Id));
        }

        var entity = await _context.SubjectRecords.FindAsync(dto.Id.Value);
        if (entity is null)
        {
            throw new KeyNotFoundException($"CourseRecord with Id {dto.Id} not found.");
        }

        entity.ClassId = dto.ClassId;
        entity.CourseId = dto.CourseId;
        entity.AcademicYearId = dto.AcademicYearId;
        entity.TypeId = dto.TypeId;

        await _context.SaveChangesAsync();
        return _mapper.Map<UpdateAcademicYearDTO>(entity);
    }

    public async Task<bool> DeleteAcademicYearAsyncRepo(int id)
    {
        var entity = await _context.SubjectRecords.FindAsync(id);
        if (entity is null)
        {
            throw new KeyNotFoundException($"CourseRecord with Id {id} not found.");
        }

        _context.SubjectRecords.Remove(entity);
        var affectedRows = await _context.SaveChangesAsync();
        return affectedRows > 0;
    }

    public async Task<bool> CheckDuplicateRepo(UpdateSubjectRecordDTO dto)
    {
        var isDuplicate = await _context.SubjectRecords.AnyAsync(x =>
            x.ClassId == dto.ClassId &&
            x.AcademicYearId == dto.AcademicYearId &&
            x.SubjectId == dto.SubjectId &&
            x.Id != dto.Id); // update করার সময় নিজেকে বাদ দিতে

        if (isDuplicate)
        {
            throw new ArgumentException("The same subject is already stored in same class");
        }

        return true;
    }
    
    
    
    
    
}