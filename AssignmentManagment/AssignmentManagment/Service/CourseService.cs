using AssignmentManagment.DTO;
using AssignmentManagment.Interface;

namespace AssignmentManagment.Service;

public class CourseService
{
    private readonly ICourse _courseRepo;

    public CourseService(ICourse courseRepo)
    {
        _courseRepo = courseRepo;
    }

    public async Task<List<CourseDTO>> GetAsyncService()
    {
        return await _courseRepo.GetAsync();
    }

    public async Task<CourseDTO?> GetByIdAsyncService(int id)
    {
        return await _courseRepo.GetByIdAsync(id);
    }

    public async Task<CourseDTO?> SetCourseAsyncService(string name)
    {
        var normalizedName = name.Trim();
        var exists = (await _courseRepo.GetAsync())
            .Any(x => x.Name == normalizedName);

        if (exists)
            return null;

        return await _courseRepo.SetCourseAsync(normalizedName);
    }

    public async Task<UpdateCourseDTO?> UpdateCourseAsyncService(UpdateCourseDTO dto)
    {
        if (!string.IsNullOrWhiteSpace(dto.Name))
            dto.Name = dto.Name.Trim();

        return await _courseRepo.UpdateCourseAsync(dto);
    }

    public async Task<bool> DeleteCourseAsyncService(int id)
    {
        return await _courseRepo.DeleteCourseAsync(id);
    }
}
