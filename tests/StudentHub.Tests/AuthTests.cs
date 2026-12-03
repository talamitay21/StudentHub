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
  public async Task Swagger_IsPublic_ButDataEndpointsStillRequireToken()
  {
    HttpClient anonymous = factory.CreateClientAs(null);

    HttpResponseMessage swagger = await anonymous.GetAsync("/swagger/v1/swagger.json", CancellationToken);
    HttpResponseMessage data = await anonymous.GetAsync("/course/get-all", CancellationToken);

    Assert.Equal(HttpStatusCode.OK, swagger.StatusCode);
    Assert.Equal(HttpStatusCode.Unauthorized, data.StatusCode);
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

  private async Task<int> CreateCourseAsync(int? teacherId = null)
  {
    HttpResponseMessage response = await factory.CreateClientAs(UserRole.Admin).PostAsJsonAsync("/course/create",
      new { code = $"A-{Guid.NewGuid():N}"[..20], title = "Auth course", teacherId, capacity = 10 }, CancellationToken);
    return (await response.ReadAsync<CourseResponse>(CancellationToken))!.Id;
  }

  [Fact]
  public async Task Teacher_CannotEditCourseTheyDoNotTeach()
  {
    int otherTeacher = await CreateUserAsync(UserRole.Teacher);
    int courseId = await CreateCourseAsync(teacherId: otherTeacher);

    HttpResponseMessage response = await factory.CreateClientAs(UserRole.Teacher).PutAsJsonAsync("/course/update",
      new { id = courseId, code = $"X-{Guid.NewGuid():N}"[..20], title = "Hijacked", capacity = 10 }, CancellationToken);

    Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
  }

  [Fact]
  public async Task Teacher_CanEditTheirOwnCourse()
  {
    int courseId = await CreateCourseAsync(teacherId: factory.DemoUserId(UserRole.Teacher));

    HttpResponseMessage response = await factory.CreateClientAs(UserRole.Teacher).PutAsJsonAsync("/course/update",
      new { id = courseId, code = $"O-{Guid.NewGuid():N}"[..20], title = "Own course", capacity = 10, teacherId = factory.DemoUserId(UserRole.Teacher) }, CancellationToken);

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
  }

  [Fact]
  public async Task Teacher_CreatingACourse_BecomesItsTeacher()
  {
    HttpResponseMessage response = await factory.CreateClientAs(UserRole.Teacher).PostAsJsonAsync("/course/create",
      new { code = $"T-{Guid.NewGuid():N}"[..20], title = "Mine", capacity = 10, teacherId = 999999 }, CancellationToken);

    CourseResponse? course = await response.ReadAsync<CourseResponse>(CancellationToken);
    Assert.Equal(factory.DemoUserId(UserRole.Teacher), course!.TeacherId);
  }

  [Fact]
  public async Task Teacher_CannotViewRosterOfAnotherTeachersCourse()
  {
    int otherTeacher = await CreateUserAsync(UserRole.Teacher);
    int courseId = await CreateCourseAsync(teacherId: otherTeacher);

    HttpResponseMessage response = await factory.CreateClientAs(UserRole.Teacher).GetAsync($"/enrollment/by-course?courseId={courseId}", CancellationToken);

    Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
  }

  [Fact]
  public async Task Student_SeesOwnEnrollments_ButNotAnotherStudents()
  {
    int courseId = await CreateCourseAsync();
    int studentId = factory.DemoUserId(UserRole.Student);
    HttpClient student = factory.CreateClientAs(UserRole.Student);
    await student.PostAsJsonAsync("/enrollment/enroll", new { studentId, courseId }, CancellationToken);

    HttpResponseMessage own = await student.GetAsync($"/enrollment/by-student?studentId={studentId}", CancellationToken);
    HttpResponseMessage other = await student.GetAsync($"/enrollment/by-student?studentId={factory.DemoUserId(UserRole.Admin)}", CancellationToken);
    IReadOnlyList<EnrollmentResponse>? list = await own.ReadAsync<IReadOnlyList<EnrollmentResponse>>(CancellationToken);

    Assert.Equal(HttpStatusCode.OK, own.StatusCode);
    Assert.Contains(list!, enrollment => enrollment.CourseId == courseId);
    Assert.Equal(HttpStatusCode.Forbidden, other.StatusCode);
  }

  private async Task<int> CreateUserAsync(UserRole role)
  {
    HttpResponseMessage response = await factory.CreateClientAs(UserRole.Admin).PostAsJsonAsync("/user/create",
      new { email = $"t-{Guid.NewGuid():N}@example.com", password = "Passw0rd!", fullName = "Other Teacher", role = role.ToString() }, CancellationToken);
    return (await response.ReadAsync<UserResponse>(CancellationToken))!.Id;
  }

  private static string DemoEmail(UserRole role) => StudentHub.Data.DataSeeder.DemoUsers.Single(user => user.Role == role).Email;

  private static string DemoPassword(UserRole role) => StudentHub.Data.DataSeeder.DemoUsers.Single(user => user.Role == role).Password;
}
