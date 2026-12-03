using Microsoft.OpenApi;
using StudentHub.Auth;
using StudentHub.Data;
using StudentHub.Endpoints.Auth;
using StudentHub.Endpoints.Courses;
using StudentHub.Endpoints.Enrollments;
using StudentHub.Endpoints.Students;
using StudentHub.Endpoints.Users;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
  options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
  {
    Type = SecuritySchemeType.Http,
    Scheme = "bearer",
    BearerFormat = "JWT",
    In = ParameterLocation.Header,
    Name = "Authorization",
    Description = "Paste the accessToken returned by POST /auth/login"
  });
  options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
  {
    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
  });
});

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

string connectionString = DatabaseSetup.ResolveConnectionString(
  builder.Configuration.GetConnectionString("DefaultConnection"));
builder.Services.AddDbContext<DataContext>(options =>
  options.UseSqlServer(connectionString, sql => sql.CommandTimeout(60)));

// JWT settings come from the "Jwt" configuration section and are validated at startup
builder.Services.AddOptions<JwtOptions>()
  .Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
  .ValidateDataAnnotations()
  .ValidateOnStart();
JwtOptions jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
builder.Services.AddSingleton<TokenService>();

// Password reset links are logged only in Development; elsewhere the sender must be replaced by real email delivery
if (builder.Environment.IsDevelopment())
{
  builder.Services.AddSingleton<IPasswordResetSender, LoggingPasswordResetSender>();
}
else
{
  builder.Services.AddSingleton<IPasswordResetSender, UndeliveredPasswordResetSender>();
}

// Bearer tokens; the role claim is read as "role" and the name claim as "name"
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
  .AddJwtBearer(options =>
  {
    options.MapInboundClaims = false;
    options.TokenValidationParameters = TokenService.ValidationParameters(jwtOptions);
  });
builder.Services.AddAuthorization(Policies.Configure);

// Registers the command and query handlers
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<Program>());

builder.Services.AddHealthChecks()
  .AddDbContextCheck<DataContext>();

WebApplication app = builder.Build();

await app.MigrateAndSeedDatabaseAsync();

app.UseExceptionHandler();
app.UseStatusCodePages();

// Swagger is public documentation. It is registered before authentication so the role-policy fallback does not block it.
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();
app.MapStudentEndpoints();
app.MapUserEndpoints();
app.MapCourseEndpoints();
app.MapEnrollmentEndpoints();
app.MapHealthChecks("/health").AllowAnonymous();

// Redirection to Swagger UI
app.MapGet("/", () => Results.Redirect("/swagger/index.html"))
  .AllowAnonymous()
  .ExcludeFromDescription();

await app.RunAsync();
