using AssignmentManagment.Data;
using AssignmentManagment.DTO;

namespace AssignmentManagment.Interface;

public interface IUserType
{
    Task<List<UserTypeDTO>> GetAsync();
    Task<UserTypeDTO?> GetByIdAsync(int id);
    Task<UserTypeDTO?> SetUserTypeAsync(string typeName);
    Task<UpdateUserTypeDTO?> UpdateUserTypeAsync(UpdateUserTypeDTO dto);
    Task<bool> DeleteUserTypeAsync(int id);
}
