using AssignmentManagment.DTO;
using AssignmentManagment.Repo;
using Xunit;

namespace AssignmentManagment.Tests;

public class SubmissionAssignmentRepoTests
{
    private readonly string _tempRoot;

    public SubmissionAssignmentRepoTests()
    {
        _tempRoot = Path.Combine(Path.GetTempPath(), "assignment-tests", Guid.NewGuid().ToString("N"));
    }

    private SubmissionAssignmentRepo CreateRepo(string dbName, out AssignmentManagment.Data.ApplicationDbContext context)
    {
        context = TestHelpers.CreateContext(dbName);
        return new SubmissionAssignmentRepo(
            context,
            TestHelpers.CreateMapper(),
            TestHelpers.CreateTempWebHost(_tempRoot));
    }

    private static SubmissionAssignmentDTO NewDto(int assignmentId, int studentId, int statusId = 1)
    {
        return new SubmissionAssignmentDTO
        {
            AssignmentId = assignmentId,
            StudentId = studentId,
            StatusId = statusId,
            File = TestHelpers.CreateFormFile()
        };
    }

    [Fact]
    public async Task Create_StoresSubmission_AndSetsServerTimestamp()
    {
        var repo = CreateRepo(nameof(Create_StoresSubmission_AndSetsServerTimestamp), out var context);
        var before = DateTime.UtcNow.AddSeconds(-1);

        var result = await repo.SetSubmissionAssignmentAsyncRepo(NewDto(1, 5));

        Assert.NotNull(result);
        Assert.Equal(1, result.AssignmentId);
        Assert.Equal(5, result.StudentId);
        Assert.True(result.SubmissionTime >= before && result.SubmissionTime <= DateTime.UtcNow.AddSeconds(1));
        Assert.StartsWith("/uploads/submissions/", result.FilePath);
    }

    [Fact]
    public async Task Create_DuplicateSubmission_ThrowsInvalidOperation()
    {
        var repo = CreateRepo(nameof(Create_DuplicateSubmission_ThrowsInvalidOperation), out _);
        await repo.SetSubmissionAssignmentAsyncRepo(NewDto(1, 5));

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => repo.SetSubmissionAssignmentAsyncRepo(NewDto(1, 5)));

        Assert.Contains("already submitted", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Create_SameStudent_DifferentAssignment_IsAllowed()
    {
        var repo = CreateRepo(nameof(Create_SameStudent_DifferentAssignment_IsAllowed), out _);
        await repo.SetSubmissionAssignmentAsyncRepo(NewDto(1, 5));

        var second = await repo.SetSubmissionAssignmentAsyncRepo(NewDto(2, 5));

        Assert.Equal(2, second.AssignmentId);
    }

    [Fact]
    public async Task Update_AllowsStatusChange_WhenSubmissionIsConfirmed()
    {
        var repo = CreateRepo(nameof(Update_AllowsStatusChange_WhenSubmissionIsConfirmed), out _);
        var created = await repo.SetSubmissionAssignmentAsyncRepo(NewDto(1, 5, statusId: 3)); // confirmed

        var updated = await repo.UpdateSubmissionAssignmentAsyncRepo(new UpdateSubmissionAssignmentDTO
        {
            Id = created.Id,
            AssignmentId = 1,
            StudentId = 5,
            StatusId = 2,
            Marks = 88
        });

        Assert.Equal(2, updated.StatusId);
        Assert.Equal(88, updated.Marks);
    }

    [Fact]
    public async Task Update_UnknownSubmission_ThrowsKeyNotFound()
    {
        var repo = CreateRepo(nameof(Update_UnknownSubmission_ThrowsKeyNotFound), out _);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            repo.UpdateSubmissionAssignmentAsyncRepo(new UpdateSubmissionAssignmentDTO
            {
                Id = 999,
                AssignmentId = 1,
                StudentId = 5,
                StatusId = 2,
                Marks = 50
            }));
    }

    [Fact]
    public async Task GetByStudentId_ReturnsOnlyThatStudentsSubmissions()
    {
        var repo = CreateRepo(nameof(GetByStudentId_ReturnsOnlyThatStudentsSubmissions), out _);
        await repo.SetSubmissionAssignmentAsyncRepo(NewDto(1, 5));
        await repo.SetSubmissionAssignmentAsyncRepo(NewDto(2, 5));
        await repo.SetSubmissionAssignmentAsyncRepo(NewDto(3, 6));

        var result = await repo.GetByStudentIdAsync(5);

        Assert.Equal(2, result.Count);
        Assert.All(result, r => Assert.Equal(5, r.StudentId));
    }

    [Fact]
    public async Task Delete_RemovesSubmission_ReturnsTrue()
    {
        var repo = CreateRepo(nameof(Delete_RemovesSubmission_ReturnsTrue), out var context);
        var created = await repo.SetSubmissionAssignmentAsyncRepo(NewDto(1, 5));

        var deleted = await repo.DeleteSubmissionAssignmentAsync(created.Id);

        Assert.True(deleted);
        Assert.False(context.SubmissionAssignments.Any(s => s.Id == created.Id));
    }

    [Fact]
    public async Task Delete_UnknownSubmission_ReturnsFalse()
    {
        var repo = CreateRepo(nameof(Delete_UnknownSubmission_ReturnsFalse), out _);

        var deleted = await repo.DeleteSubmissionAssignmentAsync(999);

        Assert.False(deleted);
    }
}
