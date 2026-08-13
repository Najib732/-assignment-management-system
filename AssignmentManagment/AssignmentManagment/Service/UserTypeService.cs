using AssignmentManagment.DTO;
using AssignmentManagment.Interface;

namespace AssignmentManagment.Service;

public class UserTypeService
{
    private readonly IUserType _userTypeRepo;

    public UserTypeService(IUserType userTypeRepo)
    {
        _userTypeRepo = userTypeRepo;
    }

    public async Task<List<UserTypeDTO>> GetAsyncService()
    {
        return await _userTypeRepo.GetAsync();
    }

    public async Task<UserTypeDTO?> GetByIdAsyncService(int id)
    {
        return await _userTypeRepo.GetByIdAsync(id);
    }

    public async Task<UserTypeDTO?> SetUserTypeAsyncService(string typeName)
    {
        var normalizedTypeName = typeName.Trim();
        var exists = (await _userTypeRepo.GetAsync())
            .Any(x => x.TypeName == normalizedTypeName);

        if (exists)
            return null;

        return await _userTypeRepo.SetUserTypeAsync(normalizedTypeName);
    }

    public async Task<UpdateUserTypeDTO?> UpdateUserTypeAsyncService(UpdateUserTypeDTO dto)
    {
        if (!string.IsNullOrWhiteSpace(dto.TypeName))
            dto.TypeName = dto.TypeName.Trim();

        return await _userTypeRepo.UpdateUserTypeAsync(dto);
    }

    public async Task<bool> DeleteUserTypeAsyncService(int id)
    {
        return await _userTypeRepo.DeleteUserTypeAsync(id);
    }
}
