using StudentHub.Data;
using StudentHub.Endpoints.Courses;
using StudentHub.Endpoints.Enrollments;
using StudentHub.Endpoints.Students;
using StudentHub.Endpoints.Users;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Errors are returned as RFC 9457 problem details, without exception details
builder.Services.AddProblemDetails();
builder.Services.Configure<ExceptionHandlerOptions>(options =>
  // Bad requests (for example a missing query parameter) keep their 4xx status instead of becoming 500
  options.StatusCodeSelector = exception => exception is BadHttpRequestException badRequest
    ? badRequest.StatusCode
    : StatusCodes.Status500InternalServerError);

// Enums (such as user roles) are sent and received as their names, e.g. "Teacher"
builder.Services.ConfigureHttpJsonOptions(options =>
  options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Validates endpoint parameters (the request types' data annotations) before the handlers run
builder.Services.AddValidation();

string connectionString = DatabaseSetup.ResolveSqliteConnectionString(
  builder.Configuration.GetConnectionString("DefaultConnection"),
  builder.Environment.ContentRootPath);
builder.Services.AddDbContext<DataContext>(options =>
  options.UseSqlite(connectionString, sqlite => sqlite.CommandTimeout(60)));

// Registers the command and query handlers
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<Program>());

builder.Services.AddHealthChecks()
  .AddDbContextCheck<DataContext>();

WebApplication app = builder.Build();

await app.MigrateAndSeedDatabaseAsync();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseSwagger();
app.UseSwaggerUI();

app.MapStudentEndpoints();
app.MapUserEndpoints();
app.MapCourseEndpoints();
app.MapEnrollmentEndpoints();
app.MapHealthChecks("/health");

// Redirection to Swagger UI
app.MapGet("/", () => Results.Redirect("/swagger/index.html"))
  .ExcludeFromDescription();

await app.RunAsync();
