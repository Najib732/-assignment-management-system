using AssignmentManagment.Data;
using AssignmentManagment.DTO;
using AssignmentManagment.Interface;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagment.Repo;

public class UserTypeRepo : DbRepo, IUserType
{
    public UserTypeRepo(ApplicationDbContext context, IMapper mapper) : base(context, mapper)
    {
    }

    public async Task<List<UserTypeDTO>> GetAsync()
    {
        var values = await _context.UserTypes.ToListAsync();
        return _mapper!.Map<List<UserTypeDTO>>(values);
    }

    public async Task<UserTypeDTO?> GetByIdAsync(int id)
    {
        var value = await _context.UserTypes.FindAsync(id);
        return value == null ? null : _mapper!.Map<UserTypeDTO>(value);
    }

    public async Task<UserTypeDTO?> SetUserTypeAsync(string typeName)
    {
        var userType = new UserType { TypeName = typeName };

        await _context.UserTypes.AddAsync(userType);
        await _context.SaveChangesAsync();
        return _mapper!.Map<UserTypeDTO>(userType);
    }

    public async Task<UpdateUserTypeDTO?> UpdateUserTypeAsync(UpdateUserTypeDTO dto)
    {
        var userType = await _context.UserTypes.FindAsync(dto.Id);
        if (userType == null)
            return null;

        userType.TypeName = dto.TypeName;
        await _context.SaveChangesAsync();
        return _mapper!.Map<UpdateUserTypeDTO>(userType);
    }

    public async Task<bool> DeleteUserTypeAsync(int id)
    {
        var userType = await _context.UserTypes.FindAsync(id);
        if (userType == null) return false;

        _context.UserTypes.Remove(userType);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }
}
