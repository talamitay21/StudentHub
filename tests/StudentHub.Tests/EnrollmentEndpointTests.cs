using System.Net;
using System.Net.Http.Json;
using StudentHub.Models;

namespace StudentHub.Tests;

public class EnrollmentEndpointTests(StudentsApiFactory factory) : IClassFixture<StudentsApiFactory>
{
  private readonly HttpClient _client = factory.CreateClientAs(UserRole.Admin);

  private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

  [Fact]
  public async Task Enroll_CreatesEnrollment_AndRejectsDuplicate()
  {
    int studentId = await CreateUserAsync("enr", "Enroll Student", "Student");
    int courseId = await CreateCourseAsync(capacity: 10);

    HttpResponseMessage first = await _client.PostAsJsonAsync("/enrollment/enroll", new { studentId, courseId }, CancellationToken);
    HttpResponseMessage second = await _client.PostAsJsonAsync("/enrollment/enroll", new { studentId, courseId }, CancellationToken);

    Assert.Equal(HttpStatusCode.OK, first.StatusCode);
    EnrollmentResponse? enrollment = await first.ReadAsync<EnrollmentResponse>(CancellationToken);
    Assert.Equal(studentId, enrollment!.StudentId);
    Assert.Equal(courseId, enrollment.CourseId);
    Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
  }

  [Fact]
  public async Task Enroll_ReturnsConflict_WhenCourseIsFull()
  {
    int courseId = await CreateCourseAsync(capacity: 1);
    int firstStudent = await CreateUserAsync("full1", "First In", "Student");
    int secondStudent = await CreateUserAsync("full2", "Too Late", "Student");
    await _client.PostAsJsonAsync("/enrollment/enroll", new { studentId = firstStudent, courseId }, CancellationToken);

    HttpResponseMessage response = await _client.PostAsJsonAsync("/enrollment/enroll", new { studentId = secondStudent, courseId }, CancellationToken);

    Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
  }

  [Fact]
  public async Task Enroll_ReturnsNotFound_ForUserWhoIsNotAStudent()
  {
    int teacherId = await CreateUserAsync("notstudent", "A Teacher", "Teacher");
    int courseId = await CreateCourseAsync(capacity: 10);

    HttpResponseMessage response = await _client.PostAsJsonAsync("/enrollment/enroll", new { studentId = teacherId, courseId }, CancellationToken);

    Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
  }

  [Fact]
  public async Task Enroll_ReturnsNotFound_ForUnknownCourse()
  {
    int studentId = await CreateUserAsync("nocourse", "No Course", "Student");

    HttpResponseMessage response = await _client.PostAsJsonAsync("/enrollment/enroll", new { studentId, courseId = 999999 }, CancellationToken);

    Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
  }

  [Fact]
  public async Task Unenroll_RemovesEnrollment_AndFreesSeat()
  {
    int courseId = await CreateCourseAsync(capacity: 1);
    int studentId = await CreateUserAsync("unenr", "Leaving Student", "Student");
    await _client.PostAsJsonAsync("/enrollment/enroll", new { studentId, courseId }, CancellationToken);

    HttpResponseMessage removed = await _client.DeleteAsync($"/enrollment/unenroll?studentId={studentId}&courseId={courseId}", CancellationToken);
    HttpResponseMessage removedAgain = await _client.DeleteAsync($"/enrollment/unenroll?studentId={studentId}&courseId={courseId}", CancellationToken);
    HttpResponseMessage reenroll = await _client.PostAsJsonAsync("/enrollment/enroll", new { studentId, courseId }, CancellationToken);

    Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
    Assert.Equal(HttpStatusCode.NotFound, removedAgain.StatusCode);
    Assert.Equal(HttpStatusCode.OK, reenroll.StatusCode);
  }

  [Fact]
  public async Task ByCourse_ListsEnrolledStudents()
  {
    int courseId = await CreateCourseAsync(capacity: 10);
    int studentId = await CreateUserAsync("list", "Listed Student", "Student");
    await _client.PostAsJsonAsync("/enrollment/enroll", new { studentId, courseId }, CancellationToken);

    HttpResponseMessage response = await _client.GetAsync($"/enrollment/by-course?courseId={courseId}", CancellationToken);
    IReadOnlyList<EnrollmentResponse>? list = await response.ReadAsync<IReadOnlyList<EnrollmentResponse>>(CancellationToken);

    EnrollmentResponse listed = Assert.Single(list!);
    Assert.Equal("Listed Student", listed.StudentName);
  }

  private async Task<int> CreateUserAsync(string prefix, string fullName, string role)
  {
    HttpResponseMessage response = await _client.PostAsJsonAsync("/user/create",
      new { email = $"{prefix}-{Guid.NewGuid():N}@example.com", password = "Passw0rd!", fullName, role }, CancellationToken);
    return (await response.ReadAsync<UserResponse>(CancellationToken))!.Id;
  }

  private async Task<int> CreateCourseAsync(int capacity)
  {
    HttpResponseMessage response = await _client.PostAsJsonAsync("/course/create",
      new { code = $"E-{Guid.NewGuid():N}"[..20], title = "Enrollment course", capacity }, CancellationToken);
    return (await response.ReadAsync<CourseResponse>(CancellationToken))!.Id;
  }
}
