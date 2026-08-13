using AssignmentManagment.Data;
using AutoMapper;
using AssignmentManagment.DTO;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagment.Repo;

public class AssignmentStatusRepo : DbRepo, IAssignmentStatusRepo
{
    public AssignmentStatusRepo(ApplicationDbContext context, IMapper mapper) : base(context, mapper)
    {
    }

    public async Task<List<AssignmentStatusDTO>> GetAsyncRepo()
    {
        var value = await _context.AssignmentStatuses.ToListAsync();
        return _mapper.Map<List<AssignmentStatusDTO>>(value);
    }

    public async Task<AssignmentStatusDTO?> GetAsyncIdRepo(int id)
    {
        var value = await _context.AssignmentStatuses.FindAsync(id);
        return value == null ? null : _mapper.Map<AssignmentStatusDTO>(value);
    }

    public async Task<AssignmentStatusDTO> SetAssignmentStatusAsyncRepo(AssignmentStatusDTO dto)
    {
        var value = _mapper.Map<AssignmentStatus>(dto);
        await _context.AssignmentStatuses.AddAsync(value);
        await _context.SaveChangesAsync();
        return _mapper.Map<AssignmentStatusDTO>(value);
    }

    public async Task<UpdateAssignmentStatusDTO> UpdateAssignmentStatusAsyncRepo(UpdateAssignmentStatusDTO dto)
    {
        var statusValue = await _context.AssignmentStatuses.FindAsync(dto.Id);

        if (statusValue == null)
        {
            throw new KeyNotFoundException($"AssignmentStatus with Id {dto.Id} not found.");
        }

        _mapper.Map(dto, statusValue);

        await _context.SaveChangesAsync();

        return _mapper.Map<UpdateAssignmentStatusDTO>(statusValue);
    }

    public async Task<bool> DeleteAssignmentStatusAsync(int id)
    {
        var status = await _context.AssignmentStatuses.FindAsync(id);

        if (status == null)
        {
            return false;
        }

        _context.AssignmentStatuses.Remove(status);
        await _context.SaveChangesAsync();

        return true;
    }
}