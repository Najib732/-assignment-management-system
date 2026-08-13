using AssignmentManagment.Data;
using AssignmentManagment.DTO;
using AssignmentManagment.Interface;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagment.Repo;

public class SectionRecordRepo : DbRepo, ISectionRecord
{
    public SectionRecordRepo(ApplicationDbContext context, IMapper mapper) : base(context, mapper)
    {
    }

    public async Task<List<SectionRecordDTO>> GetAsync()
    {
        var values = await _context.SectionRecords.ToListAsync();
        return _mapper!.Map<List<SectionRecordDTO>>(values);
    }

    public async Task<SectionRecordDTO?> GetByIdAsync(int id)
    {
        var value = await _context.SectionRecords.FindAsync(id);
        return value == null ? null : _mapper!.Map<SectionRecordDTO>(value);
    }

    public async Task<SectionRecordDTO?> SetSectionRecordAsync(SectionRecordDTO dto)
    {
        var sectionRecord = new SectionRecord
        {
            SectionId = dto.SectionId,
            ClassId = dto.ClassId,
            AcademicYearId = dto.AcademicYearId
        };

        await _context.SectionRecords.AddAsync(sectionRecord);
        await _context.SaveChangesAsync();
        return _mapper!.Map<SectionRecordDTO>(sectionRecord);
    }

    public async Task<UpdateSectionRecordDTO?> UpdateSectionRecordAsync(UpdateSectionRecordDTO dto)
    {
        var sectionRecord = await _context.SectionRecords.FindAsync(dto.Id);
        if (sectionRecord == null) return null;

        if (dto.SectionId.HasValue)
            sectionRecord.SectionId = dto.SectionId.Value;

        if (dto.ClassId.HasValue)
            sectionRecord.ClassId = dto.ClassId.Value;

        if (dto.AcademicYearId.HasValue)
            sectionRecord.AcademicYearId = dto.AcademicYearId.Value;

        await _context.SaveChangesAsync();
        return _mapper!.Map<UpdateSectionRecordDTO>(sectionRecord);
    }

    public async Task<bool> DeleteSectionRecord(int id)
    {
        var sectionRecord = await _context.SectionRecords.FindAsync(id);
        if (sectionRecord == null) return false;

        _context.SectionRecords.Remove(sectionRecord);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }
}
