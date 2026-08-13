using AssignmentManagment.DTO;
using AssignmentManagment.Interface;

namespace AssignmentManagment.Service;

public class StudentAcademicProfileService
{
    private readonly IStudentAcademicProfile _profileRepo;

    public StudentAcademicProfileService(IStudentAcademicProfile profileRepo)
    {
        _profileRepo = profileRepo;
    }

    public async Task<List<StudentAcademicProfileDTO>> GetAsyncService()
    {
        return await _profileRepo.GetAsync();
    }



    public async Task<StudentAcademicProfileDTO?> GetByUserAndYearAsyncService(int userId, int academicYearId)
    {
        return await _profileRepo.GetByUserAndYearAsync(userId, academicYearId);
    }

    public async Task<StudentAcademicProfileDTO?> CreateAsyncService(StudentAcademicProfileDTO dto)
    {
        return await _profileRepo.CreateAsync(dto);
    }

    public async Task<UpdateStudentAcademicProfileDTO?> UpdateAsyncService(UpdateStudentAcademicProfileDTO dto)
    {
        return await _profileRepo.UpdateAsync(dto);
    }

    public async Task<bool> DeleteAsyncService(int id)
    {
        return await _profileRepo.DeleteAsync(id);
    }
}