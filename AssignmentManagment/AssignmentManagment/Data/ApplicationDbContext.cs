namespace AssignmentManagment.Data;

using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserType> UserTypes { get; set; }
    public DbSet<AcademicYear> AcademicYears { get; set; }
    
    public DbSet<User> Users { get; set; }
    public DbSet<CourseType> CourseTypes { get; set; }
    
    public DbSet<Class> Class { get; set; }
    public DbSet<Section> Sections { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Subject> Subjects { get; set; }
    public DbSet<SectionRecord> SectionRecords { get; set; }
    
    public DbSet<SubjectRecord> SubjectRecords { get; set; }
    public DbSet<StudentAcademicProfile> StudentAcademicProfiles { get; set; }
    public DbSet<TeacherAcademicProfile> TeacherAcademicProfiles { get; set; }
    
    public DbSet<Assignment> Assignments { get; set; }
    public DbSet<AssignmentStatus> AssignmentStatuses { get; set; }
    public DbSet<SubmissionAssignment> SubmissionAssignments { get; set; }

}
