using AssignmentManagment.Data;
using AutoMapper;

namespace AssignmentManagment.Repo;

public class DbRepo
{
    protected ApplicationDbContext? _context;
    protected IMapper? _mapper;
    public DbRepo(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public DbRepo(IMapper mapper)
    {
        _mapper = mapper;   
    }

    // দুইটাই লাগলে
    public DbRepo(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    
}