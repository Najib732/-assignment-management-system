using AssignmentManagment.Data;
using AssignmentManagment.Repo;
using Xunit;

namespace AssignmentManagment.Tests;

public class UserRepoTests
{
    private static UserRepo CreateRepo(string dbName, out ApplicationDbContext context)
    {
        context = TestHelpers.CreateContext(dbName);
        SeedUserTypes(context);
        return new UserRepo(context, TestHelpers.CreateMapper());
    }

    private static void SeedUserTypes(ApplicationDbContext context)
    {
        if (!context.UserTypes.Any())
        {
            context.UserTypes.AddRange(
                new UserType { Id = 1, TypeName = "Admin" },
                new UserType { Id = 2, TypeName = "Teacher" },
                new UserType { Id = 3, TypeName = "Student" });
            context.SaveChanges();
        }
    }

    [Fact]
    public async Task SetUserAsync_StoresHashedPassword()
    {
        var repo = CreateRepo(nameof(SetUserAsync_StoresHashedPassword), out var context);

        var created = await repo.SetUserAsync(0, "Alice", "alice@school.edu", "P@ssw0rd!", 1);

        Assert.NotEqual("P@ssw0rd!", created.Password);
        var stored = context.Users.Single(u => u.Id == created.Id);
        Assert.NotEqual("P@ssw0rd!", stored.Password);
        Assert.Contains("AQAAAA", stored.Password);
    }

    [Fact]
    public async Task SetUserAsync_PopulatesUserTypeName()
    {
        var repo = CreateRepo(nameof(SetUserAsync_PopulatesUserTypeName), out _);

        var created = await repo.SetUserAsync(0, "Bob", "bob@school.edu", "P@ssw0rd!", 2);

        Assert.Equal("Teacher", created.UserTypeName);
    }

    [Fact]
    public async Task AuthenticateAsync_ReturnsUser_ForValidCredentials()
    {
        var repo = CreateRepo(nameof(AuthenticateAsync_ReturnsUser_ForValidCredentials), out _);
        await repo.SetUserAsync(0, "Alice", "alice@school.edu", "P@ssw0rd!", 3);

        var user = await repo.AuthenticateAsync("alice@school.edu", "P@ssw0rd!");

        Assert.NotNull(user);
        Assert.Equal("Alice", user!.Name);
        Assert.Equal("Student", user.UserTypeName);
    }

    [Fact]
    public async Task AuthenticateAsync_ReturnsNull_ForWrongPassword()
    {
        var repo = CreateRepo(nameof(AuthenticateAsync_ReturnsNull_ForWrongPassword), out _);
        await repo.SetUserAsync(0, "Alice", "alice@school.edu", "P@ssw0rd!", 3);

        var user = await repo.AuthenticateAsync("alice@school.edu", "wrong-password");

        Assert.Null(user);
    }

    [Fact]
    public async Task AuthenticateAsync_ReturnsNull_ForUnknownEmail()
    {
        var repo = CreateRepo(nameof(AuthenticateAsync_ReturnsNull_ForUnknownEmail), out _);

        var user = await repo.AuthenticateAsync("nobody@school.edu", "P@ssw0rd!");

        Assert.Null(user);
    }

    [Fact]
    public async Task EmailExistsAsync_ReflectsExistingEmails()
    {
        var repo = CreateRepo(nameof(EmailExistsAsync_ReflectsExistingEmails), out _);
        await repo.SetUserAsync(0, "Alice", "alice@school.edu", "P@ssw0rd!", 3);

        Assert.True(await repo.EmailExistsAsync("alice@school.edu"));
        Assert.False(await repo.EmailExistsAsync("other@school.edu"));
    }
}
