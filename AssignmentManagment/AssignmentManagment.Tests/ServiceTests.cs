using AssignmentManagment.DTO;
using AssignmentManagment.Repo;
using AssignmentManagment.Service;
using AssignmentManagment.Services;
using Moq;
using Xunit;

namespace AssignmentManagment.Tests;

public class SubmissionAssignmentServiceTests
{
    [Fact]
    public async Task GetSubmissionById_UnknownId_ThrowsKeyNotFound()
    {
        var repo = new Mock<ISubmissionAssignmentRepo>();
        repo.Setup(r => r.GetAsyncIdRepo(42)).ReturnsAsync((SubmissionAssignmentResponseDTO?)null);
        var service = new SubmissionAssignmentService(repo.Object);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.GetSubmissionById(42));
    }

    [Fact]
    public async Task GetSubmissionById_ExistingId_ReturnsSubmission()
    {
        var dto = new SubmissionAssignmentResponseDTO { Id = 1, AssignmentId = 1, StudentId = 5, StatusId = 1 };
        var repo = new Mock<ISubmissionAssignmentRepo>();
        repo.Setup(r => r.GetAsyncIdRepo(1)).ReturnsAsync(dto);
        var service = new SubmissionAssignmentService(repo.Object);

        var result = await service.GetSubmissionById(1);

        Assert.Equal(dto, result);
    }

    [Fact]
    public async Task CreateSubmission_PropagatesDuplicateError_FromRepository()
    {
        var repo = new Mock<ISubmissionAssignmentRepo>();
        repo.Setup(r => r.SetSubmissionAssignmentAsyncRepo(It.IsAny<SubmissionAssignmentDTO>()))
            .ThrowsAsync(new InvalidOperationException("Student has already submitted for this assignment."));
        var service = new SubmissionAssignmentService(repo.Object);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateSubmission(new SubmissionAssignmentDTO { AssignmentId = 1, StudentId = 5 }));

        Assert.Contains("already submitted", ex.Message, StringComparison.OrdinalIgnoreCase);
    }
}

public class UserServiceTests
{
    [Fact]
    public async Task Authenticate_DelegatesToRepository()
    {
        var expected = new UserDTO { Id = 1, Name = "Alice", Email = "alice@school.edu", UserTypeName = "Student" };
        var repo = new Mock<AssignmentManagment.Interface.IUser>();
        repo.Setup(r => r.AuthenticateAsync("alice@school.edu", "pw")).ReturnsAsync(expected);
        var service = new UserService(repo.Object);

        var result = await service.AuthenticateAsyncService("alice@school.edu", "pw");

        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task EmailExists_DelegatesToRepository()
    {
        var repo = new Mock<AssignmentManagment.Interface.IUser>();
        repo.Setup(r => r.EmailExistsAsync("taken@school.edu")).ReturnsAsync(true);
        var service = new UserService(repo.Object);

        Assert.True(await service.EmailExistsAsyncService("taken@school.edu"));
    }
}
