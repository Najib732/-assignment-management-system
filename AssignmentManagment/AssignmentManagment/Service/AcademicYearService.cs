using AssignmentManagment.DTO;
using AssignmentManagment.Interface;

namespace AssignmentManagment.Service;

public class AcademicYearService
{
    private readonly IAcademicYear _academicRepo;

    public AcademicYearService(IAcademicYear academicRepo)
    {
        _academicRepo = academicRepo;
    }

    public async Task<List<AcademicYearDTO>> GetAsyncService()
    {
       return await _academicRepo.GetAsync();
    }
    
    public async Task<AcademicYearDTO?> GetByIdAsyncService(int id)
    {
        return await _academicRepo.GetByIdAsync( id);
    }

    public async Task<AcademicYearDTO?> SetAcademicYearAsyncService(string year)
    {
        var normalizedYear = year.Trim();
        var exists = (await _academicRepo.GetAsync())
            .Any(x => x.Year == normalizedYear);

        if (exists)
            return null;

        return await _academicRepo.SetAcademicYearAsync(normalizedYear);
    }

 
    
    public async Task<UpdateAcademicYearDTO?> UpdateAcademicYearAsyncService(UpdateAcademicYearDTO dto)
    {
        var current = await _academicRepo.GetByIdAsync(dto.Id);
        if (current == null)
            return null;

        var nextYear = string.IsNullOrWhiteSpace(dto.Year) ? current.Year : dto.Year.Trim();
        
        var duplicateExists = await _academicRepo.CheckDuplicateRepo(dto.Year);

        if (duplicateExists)
            return null;

        dto.Year = nextYear;

        return await _academicRepo.UpdateAcademicYearAsync(dto);
    }
    
    public async Task<bool> DeleteAcademicYearAsyncService(int id)
    {
        return await _academicRepo.DeleteAcademicYearAsync(id);
    }
    

}
