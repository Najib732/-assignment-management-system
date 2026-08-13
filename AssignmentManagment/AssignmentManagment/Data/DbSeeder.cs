using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AssignmentManagment.Data;

public static class DbSeeder
{
    /// <summary>
    /// Applies pending migrations and seeds idempotent demo data so the app
    /// works out of the box on a fresh database.
    /// </summary>
    public static void Seed(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        context.Database.Migrate();

        SeedUserTypes(context);
        SeedAssignmentStatuses(context);
        SeedAcademicYears(context);
        SeedClasses(context);
        SeedSections(context);
        SeedCourseTypes(context);
        SeedCourses(context);

        var admin = SeedUser(context, "System Admin", "admin@onnorokom.school", "Admin@12345", "Admin");
        var teacher = SeedUser(context, "Demo Teacher", "teacher@onnorokom.school", "Teacher@12345", "Teacher");
        var student = SeedUser(context, "Demo Student", "student@onnorokom.school", "Student@12345", "Student");

        SeedDemoAssignment(context, teacher?.Id, student?.Id);

        context.SaveChanges();
    }

    private static void SeedUserTypes(ApplicationDbContext context)
    {
        if (context.UserTypes.Any()) return;
        context.UserTypes.AddRange(
            new UserType { TypeName = "Admin" },
            new UserType { TypeName = "Teacher" },
            new UserType { TypeName = "Student" });
        context.SaveChanges();
    }

    private static void SeedAssignmentStatuses(ApplicationDbContext context)
    {
        if (context.AssignmentStatuses.Any()) return;
        context.AssignmentStatuses.AddRange(
            new AssignmentStatus { Name = "Pending" },
            new AssignmentStatus { Name = "Confirmed" },
            new AssignmentStatus { Name = "Late" },
            new AssignmentStatus { Name = "Graded" });
        context.SaveChanges();
    }

    private static void SeedAcademicYears(ApplicationDbContext context)
    {
        if (context.AcademicYears.Any()) return;
        context.AcademicYears.AddRange(
            new AcademicYear { Year = "2025-2026" },
            new AcademicYear { Year = "2026-2027" });
        context.SaveChanges();
    }

    private static void SeedClasses(ApplicationDbContext context)
    {
        if (context.Class.Any()) return;
        context.Class.AddRange(
            new Class { Name = "Six" },
            new Class { Name = "Seven" },
            new Class { Name = "Eight" },
            new Class { Name = "Nine" },
            new Class { Name = "Ten" });
        context.SaveChanges();
    }

    private static void SeedSections(ApplicationDbContext context)
    {
        if (context.Sections.Any()) return;
        context.Sections.AddRange(
            new Section { Name = "A" },
            new Section { Name = "B" });
        context.SaveChanges();
    }

    private static void SeedCourseTypes(ApplicationDbContext context)
    {
        if (context.CourseTypes.Any()) return;
        context.CourseTypes.AddRange(
            new CourseType { TypeName = "Main" },
            new CourseType { TypeName = "Elective" });
        context.SaveChanges();
    }

    private static void SeedCourses(ApplicationDbContext context)
    {
        if (context.Courses.Any()) return;
        context.Courses.AddRange(
            new Course { Name = "Bangla" },
            new Course { Name = "English" },
            new Course { Name = "Mathematics" },
            new Course { Name = "Science" });
        context.SaveChanges();
    }

    private static User? SeedUser(ApplicationDbContext context, string name, string email, string password, string typeName)
    {
        if (context.Users.Any(u => u.Email == email)) return context.Users.First(u => u.Email == email);

        var type = context.UserTypes.FirstOrDefault(t => t.TypeName == typeName);
        if (type == null) return null;

        var hasher = new PasswordHasher<User>();
        var user = new User
        {
            Name = name,
            Email = email,
            UserTypeId = type.Id,
            Password = hasher.HashPassword(null!, password)
        };

        context.Users.Add(user);
        context.SaveChanges();
        return user;
    }

    private static void SeedDemoAssignment(ApplicationDbContext context, int? teacherId, int? studentId)
    {
        if (context.Assignments.Any() || teacherId == null) return;

        var cls = context.Class.FirstOrDefault();
        var section = context.Sections.FirstOrDefault();
        var year = context.AcademicYears.FirstOrDefault();
        var status = context.AssignmentStatuses.FirstOrDefault(s => s.Name == "Pending");

        if (cls == null || section == null || year == null) return;

        var assignment = new Assignment
        {
            TeacherId = teacherId.Value,
            ClassId = cls.Id,
            SectionId = section.Id,
            YearId = year.Id,
            Title = "Sample Assignment: Chapter 1 Problem Set",
            Description = "Seeded demo assignment. Log in as the demo teacher to edit or grade.",
            FilePath = string.Empty,
            Mark = 100,
            Deadline = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow
        };

        context.Assignments.Add(assignment);
        context.SaveChanges();

        if (studentId == null || status == null) return;

        context.SubmissionAssignments.Add(new SubmissionAssignment
        {
            AssignmentId = assignment.Id,
            StudentId = studentId.Value,
            SubmissionTime = DateTime.UtcNow,
            StatusId = status.Id,
            Marks = 0,
            FilePath = string.Empty
        });
    }
}
