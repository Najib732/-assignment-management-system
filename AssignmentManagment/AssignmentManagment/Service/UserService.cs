using AssignmentManagment.DTO;
using AssignmentManagment.Interface;

namespace AssignmentManagment.Service;

public class UserService
{
    private readonly IUser _userRepo;

    public UserService(IUser userRepo)
    {
        _userRepo = userRepo;
    }

    public async Task<List<UserDTO>> GetAsyncService()
    {
        return await _userRepo.GetAsync();
    }

    public async Task<UserDTO?> GetByIdAsyncService(int id)
    {
        return await _userRepo.GetByIdAsync(id);
    }

    public async Task<UserDTO> SetUserAsyncService(int id, string name, string email, string password, int userTypeId)
    {
        return await _userRepo.SetUserAsync(id, name, email, password, userTypeId);
    }

    public async Task<UpdateUserDTO?> UpdateUserAsyncService(UpdateUserDTO dto)
    {
        return await _userRepo.UpdateUserAsync(dto);
    }

    public async Task<bool> DeleteUserAsyncService(int id)
    {
        return await _userRepo.DeleteUserAsync(id);
    }

    public async Task<UserDTO?> AuthenticateAsyncService(string email, string password)
    {
        return await _userRepo.AuthenticateAsync(email, password);
    }

    public async Task<bool> EmailExistsAsyncService(string email)
    {
        return await _userRepo.EmailExistsAsync(email);
    }
}
