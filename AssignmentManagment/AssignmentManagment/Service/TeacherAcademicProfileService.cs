using AssignmentManagment.DTO;
using AssignmentManagment.Interface;

namespace AssignmentManagment.Service;

public class TeacherAcademicProfileService
{
    private readonly ITeacherAcademicProfile _profileRepo;

    public TeacherAcademicProfileService(ITeacherAcademicProfile profileRepo)
    {
        _profileRepo = profileRepo;
    }

    public async Task<List<TeacherAcademicProfileDTO>> GetAsyncService()
    {
        return await _profileRepo.GetAsync();
    }

    public async Task<TeacherAcademicProfileDTO?> GetByUserAndYearAsyncService(int userId, int academicYearId)
    {
        return await _profileRepo.GetByUserAndYearAsync(userId, academicYearId);
    }

    public async Task<TeacherAcademicProfileDTO?> CreateAsyncService(TeacherAcademicProfileDTO dto)
    {
        return await _profileRepo.CreateAsync(dto);
    }

    public async Task<UpdateTeacherAcademicProfileDTO?> UpdateAsyncService(UpdateTeacherAcademicProfileDTO dto)
    {
        return await _profileRepo.UpdateAsync(dto);
    }

    public async Task<bool> DeleteAsyncService(int id)
    {
        return await _profileRepo.DeleteAsync(id);
    }
}