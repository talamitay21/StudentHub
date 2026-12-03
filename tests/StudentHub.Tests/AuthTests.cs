using System.Net;
using System.Net.Http.Json;
using StudentHub.Models;

namespace StudentHub.Tests;

public class AuthTests(StudentsApiFactory factory) : IClassFixture<StudentsApiFactory>
{
  private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

  [Fact]
  public async Task Login_ReturnsBearerToken_ForValidCredentials()
  {
    HttpClient anonymous = factory.CreateClientAs(null);

    HttpResponseMessage response = await anonymous.PostAsJsonAsync("/auth/login",
      new { email = DemoEmail(UserRole.Teacher), password = DemoPassword(UserRole.Teacher) }, CancellationToken);

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    AuthTokenResponse? body = await response.ReadAsync<AuthTokenResponse>(CancellationToken);
    Assert.False(string.IsNullOrEmpty(body!.AccessToken));
    Assert.Equal("Bearer", body.TokenType);
    Assert.Equal(UserRole.Teacher, body.User.Role);
  }

  [Fact]
  public async Task Login_ReturnsUnauthorized_ForWrongPassword()
  {
    HttpResponseMessage response = await factory.CreateClientAs(null).PostAsJsonAsync("/auth/login",
      new { email = DemoEmail(UserRole.Admin), password = "wrong-password" }, CancellationToken);

    Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
  }

  [Fact]
  public async Task Login_ReturnsUnauthorized_ForUnknownEmail()
  {
    HttpResponseMessage response = await factory.CreateClientAs(null).PostAsJsonAsync("/auth/login",
      new { email = "nobody@example.com", password = "Whatever!123" }, CancellationToken);

    Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
  }

  [Fact]
  public async Task Endpoint_ReturnsUnauthorized_WithoutToken()
  {
    HttpResponseMessage response = await factory.CreateClientAs(null).GetAsync("/user/get-all", CancellationToken);

    Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
  }

  [Fact]
  public async Task Health_IsPublic()
  {
    HttpResponseMessage response = await factory.CreateClientAs(null).GetAsync("/health", CancellationToken);

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
  }

  [Fact]
  public async Task Student_CannotManageUsers()
  {
    HttpResponseMessage response = await factory.CreateClientAs(UserRole.Student).GetAsync("/user/get-all", CancellationToken);

    Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
  }

  [Fact]
  public async Task Teacher_CanReadStudents_ButCannotCreateUsers()
  {
    HttpClient teacher = factory.CreateClientAs(UserRole.Teacher);

    HttpResponseMessage read = await teacher.GetAsync("/student/get-all", CancellationToken);
    HttpResponseMessage create = await teacher.PostAsJsonAsync("/user/create",
      new { email = $"rbac-{Guid.NewGuid():N}@example.com", password = "Passw0rd!", fullName = "Not Allowed" }, CancellationToken);

    Assert.Equal(HttpStatusCode.OK, read.StatusCode);
    Assert.Equal(HttpStatusCode.Forbidden, create.StatusCode);
  }

  [Fact]
  public async Task Student_CanEnrollThemselves_ButNotAnotherStudent()
  {
    int courseId = await CreateCourseAsync();
    int studentId = factory.DemoUserId(UserRole.Student);
    HttpClient student = factory.CreateClientAs(UserRole.Student);

    HttpResponseMessage own = await student.PostAsJsonAsync("/enrollment/enroll", new { studentId, courseId }, CancellationToken);
    HttpResponseMessage other = await student.PostAsJsonAsync("/enrollment/enroll",
      new { studentId = factory.DemoUserId(UserRole.Admin), courseId }, CancellationToken);

    Assert.Equal(HttpStatusCode.OK, own.StatusCode);
    Assert.Equal(HttpStatusCode.Forbidden, other.StatusCode);
  }

  [Fact]
  public async Task Student_CanReadCourses()
  {
    HttpResponseMessage response = await factory.CreateClientAs(UserRole.Student).GetAsync("/course/get-all", CancellationToken);

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
  }

  private async Task<int> CreateCourseAsync()
  {
    HttpResponseMessage response = await factory.CreateClientAs(UserRole.Admin).PostAsJsonAsync("/course/create",
      new { code = $"A-{Guid.NewGuid():N}"[..20], title = "Auth course", capacity = 10 }, CancellationToken);
    return (await response.ReadAsync<CourseResponse>(CancellationToken))!.Id;
  }

  private static string DemoEmail(UserRole role) => StudentHub.Data.DataSeeder.DemoUsers.Single(user => user.Role == role).Email;

  private static string DemoPassword(UserRole role) => StudentHub.Data.DataSeeder.DemoUsers.Single(user => user.Role == role).Password;
}
