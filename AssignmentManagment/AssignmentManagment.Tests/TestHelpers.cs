using AssignmentManagment.AutoMapper;
using AssignmentManagment.Data;
using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;

namespace AssignmentManagment.Tests;

public static class TestHelpers
{
    public static ApplicationDbContext CreateContext(string dbName = "test-db")
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new ApplicationDbContext(options);
    }

    public static IMapper CreateMapper()
    {
        var config = new MapperConfiguration(
            cfg => cfg.AddProfile<MappingProfile>(),
            NullLoggerFactory.Instance);
        return config.CreateMapper();
    }

    /// <summary>Fake IWebHostEnvironment pointing at a temp folder for file upload tests.</summary>
    public static IWebHostEnvironment CreateTempWebHost(string root)
    {
        Directory.CreateDirectory(root);
        Directory.CreateDirectory(Path.Combine(root, "uploads", "submissions"));
        return new FakeWebHostEnvironment { ContentRootPath = root, WebRootPath = root, EnvironmentName = "Test", ApplicationName = "AssignmentManagment.Tests" };
    }

    public static IFormFile CreateFormFile(string fileName = "answer.pdf", string content = "pdf-content")
    {
        var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content));
        return new FormFile(stream, 0, stream.Length, "File", fileName);
    }

    private sealed class FakeWebHostEnvironment : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "Test";
        public IFileProvider WebRootFileProvider { get; set; } = null!;
        public string WebRootPath { get; set; } = null!;
        public string EnvironmentName { get; set; } = "Test";
        public IFileProvider ContentRootFileProvider { get; set; } = null!;
        public string ContentRootPath { get; set; } = null!;
    }
}
