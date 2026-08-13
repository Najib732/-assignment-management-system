using AssignmentManagment.DTO;
using AssignmentManagment.Interface;

namespace AssignmentManagment.Service;

public class SectionRecordService
{
    private readonly ISectionRecord _sectionRecordRepo;

    public SectionRecordService(ISectionRecord sectionRecordRepo)
    {
        _sectionRecordRepo = sectionRecordRepo;
    }

    public async Task<List<SectionRecordDTO>> GetAsyncService()
    {
        return await _sectionRecordRepo.GetAsync();
    }

    public async Task<SectionRecordDTO?> GetByIdAsyncService(int id)
    {
        return await _sectionRecordRepo.GetByIdAsync(id);
    }

    public async Task<SectionRecordDTO?> SetSectionRecordAsyncService(SectionRecordDTO dto )
    {
        var exists = (await _sectionRecordRepo.GetAsync())
            .Any(x => x.SectionId == dto.SectionId && x.ClassId == dto.ClassId && x.AcademicYearId == dto.AcademicYearId);

        if (exists)
            return null;

        return await _sectionRecordRepo.SetSectionRecordAsync(dto);
    }

    public async Task<UpdateSectionRecordDTO?> UpdateSectionRecordAsyncService(UpdateSectionRecordDTO dto)
    {
        var current = await _sectionRecordRepo.GetByIdAsync(dto.Id);
        if (current == null)
            return null;

        var nextSectionId = dto.SectionId ?? current.SectionId;
        var nextClassId = dto.ClassId ?? current.ClassId;
        var nextAcademicId = dto.AcademicYearId ?? current.AcademicYearId;

        var duplicateExists = (await _sectionRecordRepo.GetAsync())
            .Any(x =>
                x.Id != dto.Id &&
                x.SectionId == nextSectionId &&
                x.ClassId == nextClassId &&
                x.AcademicYearId == nextAcademicId);

        if (duplicateExists)
            return null;

        return await _sectionRecordRepo.UpdateSectionRecordAsync(dto);
    }

    public async Task<bool> DeleteSectionRecordAsyncService(int id)
    {
        return await _sectionRecordRepo.DeleteSectionRecord(id);
    }
}
