using System.Net;
using System.Net.Http.Json;
using StudentHub.Models;

namespace StudentHub.Tests;

public class CourseEndpointTests(StudentsApiFactory factory) : IClassFixture<StudentsApiFactory>
{
  private readonly HttpClient _client = factory.CreateClientAs(UserRole.Admin);

  private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

  [Fact]
  public async Task Create_ReturnsCourse_WithTeacher()
  {
    int teacherId = await CreateUserAsync("teacher", "Course Teacher", "Teacher");
    string code = Unique("CS");

    HttpResponseMessage response = await _client.PostAsJsonAsync("/course/create",
      new { code, title = "Intro", description = "Basics", teacherId, capacity = 25 }, CancellationToken);

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    CourseResponse? course = await response.ReadAsync<CourseResponse>(CancellationToken);
    Assert.Equal(new CourseResponse(course!.Id, code, "Intro", "Basics", teacherId, 25, 0), course);
  }

  [Fact]
  public async Task Create_ReturnsConflict_ForDuplicateCode()
  {
    string code = Unique("DUP");
    await _client.PostAsJsonAsync("/course/create", new { code, title = "First", capacity = 10 }, CancellationToken);

    HttpResponseMessage response = await _client.PostAsJsonAsync("/course/create", new { code, title = "Second", capacity = 10 }, CancellationToken);

    Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
  }

  [Fact]
  public async Task Create_ReturnsBadRequest_WhenTeacherIsNotATeacher()
  {
    int studentId = await CreateUserAsync("not-teacher", "Just A Student", "Student");

    HttpResponseMessage response = await _client.PostAsJsonAsync("/course/create",
      new { code = Unique("BAD"), title = "Wrong teacher", teacherId = studentId, capacity = 10 }, CancellationToken);

    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
  }

  [Fact]
  public async Task GetById_ReturnsNotFound_ForUnknownId()
  {
    HttpResponseMessage response = await _client.GetAsync("/course/get-by-id?id=999999", CancellationToken);

    Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
  }

  [Fact]
  public async Task Update_ChangesCourse_AndRejectsCapacityBelowEnrolledCount()
  {
    CourseResponse course = await CreateCourseAsync(capacity: 5);
    int studentId = await CreateUserAsync("upd", "Update Student", "Student");
    await _client.PostAsJsonAsync("/enrollment/enroll", new { studentId, courseId = course.Id }, CancellationToken);

    HttpResponseMessage tooSmall = await _client.PutAsJsonAsync("/course/update",
      new { id = course.Id, code = course.Code, title = "Renamed", capacity = 0 }, CancellationToken);
    Assert.Equal(HttpStatusCode.BadRequest, tooSmall.StatusCode);

    HttpResponseMessage ok = await _client.PutAsJsonAsync("/course/update",
      new { id = course.Id, code = course.Code, title = "Renamed", capacity = 3 }, CancellationToken);
    Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
    CourseResponse? updated = await ok.ReadAsync<CourseResponse>(CancellationToken);
    Assert.Equal("Renamed", updated!.Title);
    Assert.Equal(3, updated.Capacity);
    Assert.Equal(1, updated.EnrolledCount);
  }

  [Fact]
  public async Task Update_ReturnsNotFound_ForUnknownCourse()
  {
    HttpResponseMessage response = await _client.PutAsJsonAsync("/course/update",
      new { id = 999999, code = Unique("NONE"), title = "Ghost", capacity = 1 }, CancellationToken);

    Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
  }

  [Fact]
  public async Task Delete_RemovesCourse_AndItsEnrollments()
  {
    CourseResponse course = await CreateCourseAsync(capacity: 5);
    int studentId = await CreateUserAsync("del", "Delete Student", "Student");
    await _client.PostAsJsonAsync("/enrollment/enroll", new { studentId, courseId = course.Id }, CancellationToken);

    HttpResponseMessage deleted = await _client.DeleteAsync($"/course/delete?id={course.Id}", CancellationToken);
    HttpResponseMessage again = await _client.DeleteAsync($"/course/delete?id={course.Id}", CancellationToken);

    Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
    Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
    HttpResponseMessage enrollments = await _client.GetAsync($"/enrollment/by-course?courseId={course.Id}", CancellationToken);
    IReadOnlyList<EnrollmentResponse>? remaining = await enrollments.ReadAsync<IReadOnlyList<EnrollmentResponse>>(CancellationToken);
    Assert.Empty(remaining!);
  }

  private static string Unique(string prefix) => $"{prefix}-{Guid.NewGuid():N}"[..20];

  private async Task<int> CreateUserAsync(string prefix, string fullName, string role)
  {
    HttpResponseMessage response = await _client.PostAsJsonAsync("/user/create",
      new { email = $"{prefix}-{Guid.NewGuid():N}@example.com", password = "Passw0rd!", fullName, role }, CancellationToken);
    UserResponse? user = await response.ReadAsync<UserResponse>(CancellationToken);
    return user!.Id;
  }

  private async Task<CourseResponse> CreateCourseAsync(int capacity)
  {
    HttpResponseMessage response = await _client.PostAsJsonAsync("/course/create",
      new { code = Unique("C"), title = "Test course", capacity }, CancellationToken);
    return (await response.ReadAsync<CourseResponse>(CancellationToken))!;
  }
}
