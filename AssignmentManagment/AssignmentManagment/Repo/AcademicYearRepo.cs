using AssignmentManagment.Data;
using AssignmentManagment.DTO;
using AssignmentManagment.Interface;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagment.Repo;

public class AcademicYearRepo:DbRepo,IAcademicYear
{
  

    public AcademicYearRepo(ApplicationDbContext context, IMapper mapper) : base(context, mapper)
    {
    }

    public async Task<List<AcademicYearDTO>> GetAsync()
    {
        var academicYears = await _context.AcademicYears.ToListAsync();
        return _mapper.Map<List<AcademicYearDTO>>(academicYears);
    }
    
    public async Task<AcademicYearDTO?> GetByIdAsync(int id)
    {
        var academicYear = await _context.AcademicYears.FindAsync(id);
        if (academicYear == null) return null;
        return _mapper.Map<AcademicYearDTO>(academicYear);
    }
    
    public async Task<bool> CheckDuplicateRepo(string year)
    {
        var exists = await _context.AcademicYears
            .AnyAsync(x => x.Year == year);

        return exists;
    }

    public async Task<AcademicYearDTO?> SetAcademicYearAsync(string year)
    {
        var academicYear = new AcademicYear { Year = year };
        await _context.AcademicYears.AddAsync(academicYear);
        await _context.SaveChangesAsync();
        return _mapper.Map<AcademicYearDTO>(academicYear);
    }

    public async Task<UpdateAcademicYearDTO?> UpdateAcademicYearAsync(UpdateAcademicYearDTO dto)
    {
        var academicYear = await _context.AcademicYears.FindAsync(dto.Id);
        if (academicYear == null) return null;

        if (!string.IsNullOrEmpty(dto.Year))
            academicYear.Year = dto.Year;

        await _context.SaveChangesAsync();

        return _mapper.Map<UpdateAcademicYearDTO>(academicYear);   // ← এখানে ম্যাপ করা হলো
    }

    public async Task<bool> DeleteAcademicYearAsync(int id)
    {
        var academicYear = await _context.AcademicYears.FindAsync(id);
        if (academicYear == null) return false;

        _context.AcademicYears.Remove(academicYear);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }


}
