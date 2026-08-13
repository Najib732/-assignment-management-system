using AssignmentManagment.Data;
using AssignmentManagment.DTO;
using AssignmentManagment.Interface;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagment.Repo;

public class UserRepo : DbRepo, IUser
{
    public UserRepo(ApplicationDbContext context, IMapper mapper) : base(context, mapper)
    {
    }

    public async Task<List<UserDTO>> GetAsync()
    {
        var values = await _context.Users.Include(u => u.UserType).ToListAsync();
        return _mapper!.Map<List<UserDTO>>(values);
    }

    public async Task<UserDTO?> GetByIdAsync(int id)
    {
        var value = await _context.Users.Include(u => u.UserType).FirstOrDefaultAsync(u => u.Id == id);
        return value == null ? null : _mapper!.Map<UserDTO>(value);
    }

    public async Task<UserDTO> SetUserAsync(int id, string name, string email, string password, int userTypeId)
    {
        var user = new User
        {
            Name = name,
            Email = email,
            UserTypeId = userTypeId
        };

        // hash password
        var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();
        user.Password = hasher.HashPassword(user, password);

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Reload with the role so UserTypeName is populated (used for the JWT role claim).
        var createdWithType = await _context.Users.Include(u => u.UserType).FirstOrDefaultAsync(u => u.Id == user.Id);
        return _mapper!.Map<UserDTO>(createdWithType);
    }

    public async Task<UpdateUserDTO?> UpdateUserAsync(UpdateUserDTO dto)
    {
        var user = await _context.Users.FindAsync(dto.Id);
        if (user == null)
            return null;

        if (!string.IsNullOrEmpty(dto.Name))
            user.Name = dto.Name;

        if (!string.IsNullOrEmpty(dto.Email))
            user.Email = dto.Email;

        if (!string.IsNullOrEmpty(dto.Password))
        {
            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();
            user.Password = hasher.HashPassword(user, dto.Password!);
        }

        if (dto.UserTypeId.HasValue)
            user.UserTypeId = dto.UserTypeId.Value;

        await _context.SaveChangesAsync();
        return _mapper!.Map<UpdateUserDTO>(user);
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return false;

        _context.Users.Remove(user);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<UserDTO?> AuthenticateAsync(string email, string password)
    {
        var user = await _context.Users.Include(u => u.UserType).FirstOrDefaultAsync(u => u.Email == email);
        if (user == null) return null;

        var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();
        var result = hasher.VerifyHashedPassword(user, user.Password, password);
        if (result == Microsoft.AspNetCore.Identity.PasswordVerificationResult.Failed) return null;

        return _mapper!.Map<UserDTO>(user);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Users.AnyAsync(u => u.Email == email);
    }
}
