using AssignmentManagment.Data;
using AssignmentManagment.DTO;

namespace AssignmentManagment.Interface;

public interface IAcademicYear
{
    Task<List<AcademicYearDTO>> GetAsync();
    Task<AcademicYearDTO?> GetByIdAsync(int id);
    Task<AcademicYearDTO?> SetAcademicYearAsync(string year);
    Task<UpdateAcademicYearDTO?> UpdateAcademicYearAsync(UpdateAcademicYearDTO dto);
    Task<bool> DeleteAcademicYearAsync(int id);
    Task<bool> CheckDuplicateRepo(string year);

}
