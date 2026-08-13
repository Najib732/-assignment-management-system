using AssignmentManagment.Data;
using AssignmentManagment.DTO;

namespace AssignmentManagment.Interface;

public interface ISectionRecord
{
    Task<List<SectionRecordDTO>> GetAsync();
    Task<SectionRecordDTO?> GetByIdAsync(int id);
    Task<SectionRecordDTO?> SetSectionRecordAsync(SectionRecordDTO dto );
    Task<UpdateSectionRecordDTO?> UpdateSectionRecordAsync(UpdateSectionRecordDTO dto);
    Task<bool> DeleteSectionRecord(int id);
}
