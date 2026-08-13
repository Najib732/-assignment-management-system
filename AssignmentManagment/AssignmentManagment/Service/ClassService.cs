using AssignmentManagment.DTO;
using AssignmentManagment.Interface;

namespace AssignmentManagment.Service;

public class ClassService
{
    private readonly IClass _classRepo;

    public ClassService(IClass classRepo)
    {
        _classRepo = classRepo;
    }

    public async Task<List<ClassDTO>> GetAsyncService()
    {
        return await _classRepo.GetAsync();
    }

    public async Task<ClassDTO?> GetByIdAsyncService(int id)
    {
        return await _classRepo.GetByIdAsync(id);
    }

    public async Task<ClassDTO?> SetClassAsyncService(string name)
    {
        var normalizedName = name.Trim();
        var exists = await _classRepo.CheckDuplicateRepo(name);
        if (exists)
            return null;

        return await _classRepo.SetClassAsync(normalizedName);
    }

    public async Task<UpdateClassDto?> UpdateClassAsyncService(UpdateClassDto dto)
    {
        if (!string.IsNullOrWhiteSpace(dto.Name))
            dto.Name = dto.Name.Trim();

        return await _classRepo.UpdateClassAsync(dto);
    }

    public async Task<bool> DeleteClassAsyncService(int id)
    {
        return await _classRepo.DeleteClassAsync(id);
    }
}
