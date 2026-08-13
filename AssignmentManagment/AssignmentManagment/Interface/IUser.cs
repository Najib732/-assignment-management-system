using AssignmentManagment.Data;
using AssignmentManagment.DTO;

namespace AssignmentManagment.Interface;

public interface IUser
{
    Task<List<UserDTO>> GetAsync();
    Task<UserDTO?> GetByIdAsync(int id );
    Task<UserDTO> SetUserAsync(int id, string name, string email, string password, int userTypeId);
    Task<UpdateUserDTO?> UpdateUserAsync(UpdateUserDTO dto);
    Task<bool> DeleteUserAsync(int id);
    Task<UserDTO?> AuthenticateAsync(string email, string password);
    Task<bool> EmailExistsAsync(string email);
}
