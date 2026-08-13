using AssignmentManagment.Data;
using AssignmentManagment.DTO;

namespace AssignmentManagment.Interface;

public interface ISection
{
    Task<List<SectionDTO>> GetAsync();
    Task<SectionDTO?> GetByIdAsync(int id); 
    Task<SectionDTO?> SetSectionNameAsync(string name);
    Task<UpdateSectionDTO?> UpdateSectionNameAsync(UpdateSectionDTO dto);
    Task<bool> DeleteSectionNameAsync(int id);
}
