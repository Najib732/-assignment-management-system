using AssignmentManagment.AutoMapper;
using AssignmentManagment.Data;
using AssignmentManagment.Interface;
using AssignmentManagment.Repo;
using AssignmentManagment.Service;
using AssignmentManagment.Services;
using AutoMapper;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

static void LoadDotEnv(string filePath)
{
    if (!File.Exists(filePath))
        return;

    foreach (var rawLine in File.ReadAllLines(filePath))
    {
        var line = rawLine.Trim();
        if (string.IsNullOrEmpty(line) || line.StartsWith('#'))
            continue;

        var equalsIndex = line.IndexOf('=');
        if (equalsIndex <= 0)
            continue;

        var key = line[..equalsIndex].Trim();
        var value = line[(equalsIndex + 1)..].Trim();

        if ((value.StartsWith('"') && value.EndsWith('"')) || (value.StartsWith('\'') && value.EndsWith('\'')))
            value = value[1..^1];

        Environment.SetEnvironmentVariable(key, value);
    }
}

var builder = WebApplication.CreateBuilder(args);

LoadDotEnv(Path.Combine(builder.Environment.ContentRootPath, ".env"));

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");
    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException("DB_CONNECTION_STRING is missing. Set it in the .env file.");

    options.UseNpgsql(connectionString);
});

var mapperConfig = new MapperConfiguration(cfg =>
{
    cfg.AddProfile<MappingProfile>();
}, NullLoggerFactory.Instance);

builder.Services.AddSingleton<IMapper>(mapperConfig.CreateMapper());

builder.Services.AddScoped<IAcademicYear, AcademicYearRepo>();
builder.Services.AddScoped<IClass, ClassRepo>();
builder.Services.AddScoped<ISection, SectionRepo>();

builder.Services.AddScoped<ICourse, CourseRepo>();
builder.Services.AddScoped<ISubject, SubjectRepo>();
builder.Services.AddScoped<ICourseType, CoureTypeRepo>();

builder.Services.AddScoped<ISubjectRecord, SubjectRecordRepo>();
builder.Services.AddScoped<ISectionRecord, SectionRecordRepo>();

 
builder.Services.AddScoped<IUser, UserRepo>();
builder.Services.AddScoped<IUserType, UserTypeRepo>();

builder.Services.AddScoped<IStudentAcademicProfile, StudentAcademicProfileRepo>();
builder.Services.AddScoped<ITeacherAcademicProfile, TeacherAcademicProfileRepo>();

builder.Services.AddScoped<IAssignmentStatusRepo, AssignmentStatusRepo>();
builder.Services.AddScoped<ISubmissionAssignmentRepo, SubmissionAssignmentRepo>();
builder.Services.AddScoped<IAssignmentRepo, AssingmentRepo>();
builder.Services.AddScoped<AssignmentService>();
builder.Services.AddScoped<SubmissionAssignmentService>();
builder.Services.AddScoped<AssignmentStatusService>();
builder.Services.AddScoped<TeacherAcademicProfileService>();
builder.Services.AddScoped<StudentAcademicProfileService>();
builder.Services.AddScoped<AcademicYearService>();
builder.Services.AddScoped<ClassService>();
builder.Services.AddScoped<CourseService>();
builder.Services.AddScoped<CourseTypeService>();
builder.Services.AddScoped<SectionService>();
builder.Services.AddScoped<SectionRecordService>();
builder.Services.AddScoped<SubjectService>();
builder.Services.AddScoped<SubjectRecordService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<UserTypeService>();

// JWT + Authorization
var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET") ?? builder.Configuration["JWT_SECRET"];
if (string.IsNullOrEmpty(jwtSecret))
{
    // You should set JWT_SECRET in your .env file. Using fallback for development.
    Environment.SetEnvironmentVariable("JWT_SECRET", "dev_secret_replace_me");
}

builder.Services.AddSingleton<AssignmentManagment.Services.TokenService>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "JwtBearer";
    options.DefaultChallengeScheme = "JwtBearer";
}).AddJwtBearer("JwtBearer", options =>
{
    // Derive a 256-bit HMAC key from the secret the same way TokenService does,
    // so issued tokens validate.
    byte[] key;
    using (var sha = System.Security.Cryptography.SHA256.Create())
    {
        key = sha.ComputeHash(Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT_SECRET") ?? "dev_secret_replace_me"));
    }
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key),
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromMinutes(2)
    };
    // Read token from HttpOnly cookie named 'jwt' for cookie-only auth
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = ctx =>
        {
            if (string.IsNullOrEmpty(ctx.Token))
            {
                if (ctx.Request.Cookies.TryGetValue("jwt", out var cookieToken))
                {
                    ctx.Token = cookieToken;
                }
            }
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();


builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:3000")
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});
var app = builder.Build();

// Apply migrations and seed demo data (idempotent; safe on existing databases).
DbSeeder.Seed(app.Services);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
    {
        var forecast = Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast
                (
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
            .ToArray();
        return forecast;
    })
    .WithName("GetWeatherForecast")
    .WithOpenApi();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
