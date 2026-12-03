using System.Net;
using System.Net.Http.Json;
using StudentHub.Models;

namespace StudentHub.Tests;

public class StudentMergeTests(StudentsApiFactory factory) : IClassFixture<StudentsApiFactory>
{
  private readonly HttpClient _client = factory.CreateClientAs(UserRole.Admin);

  private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

  [Fact]
  public async Task Student_IsAUserWithTheStudentRole()
  {
    StudentDto created = await CreateStudentAsync("Role Check", $"role-{Guid.NewGuid():N}@example.com");

    HttpResponseMessage listed = await _client.GetAsync("/user/get-all?role=Student", CancellationToken);
    List<UserResponse>? students = (await listed.ReadAsync<List<UserResponse>>(CancellationToken))!;

    Assert.Contains(students!, user => user.Id == created.Id && user.Role == UserRole.Student);
  }

  [Fact]
  public async Task CreateStudent_ReturnsConflict_ForAnEmailAlreadyInUse()
  {
    string email = $"dupe-{Guid.NewGuid():N}@example.com";
    await CreateStudentAsync("First", email);

    HttpResponseMessage response = await _client.PostAsJsonAsync("/student/create", new { name = "Second", email }, CancellationToken);

    Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
  }

  [Fact]
  public async Task DeleteStudent_ReturnsConflict_WhileTheStudentIsEnrolled()
  {
    StudentDto student = await CreateStudentAsync("Enrolled Student", $"enrolled-{Guid.NewGuid():N}@example.com");
    int courseId = await CreateCourseAsync();
    await _client.PostAsJsonAsync("/enrollment/enroll", new { studentId = student.Id, courseId }, CancellationToken);

    HttpResponseMessage response = await _client.DeleteAsync($"/student/delete?id={student.Id}", CancellationToken);

    Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
  }

  [Fact]
  public async Task StudentsPage_ReturnsPagesWithTotalCount()
  {
    string prefix = $"Paged{Guid.NewGuid():N}"[..14];
    for (int i = 0; i < 5; i++)
    {
      await CreateStudentAsync($"{prefix} {i}", $"{prefix}-{i}-{Guid.NewGuid():N}@example.com");
    }

    PagedResult<StudentDto>? firstPage = await _client.GetFromJsonAsync<PagedResult<StudentDto>>(
      $"/student/page?search={prefix}&page=1&pageSize=2", CancellationToken);
    PagedResult<StudentDto>? lastPage = await _client.GetFromJsonAsync<PagedResult<StudentDto>>(
      $"/student/page?search={prefix}&page=3&pageSize=2", CancellationToken);

    Assert.Equal(5, firstPage!.TotalCount);
    Assert.Equal(2, firstPage.Items.Count);
    Assert.Equal(3, lastPage!.TotalPages);
    Assert.Single(lastPage.Items);
  }

  [Fact]
  public async Task UsersPage_UsesTheStoredProcedure_ForPrefixSearchAndRoleFilter()
  {
    string prefix = $"Proc{Guid.NewGuid():N}"[..12];
    await _client.PostAsJsonAsync("/user/create",
      new { email = $"{prefix}-t@example.com", password = "Passw0rd!", fullName = $"{prefix} Teacher", role = "Teacher" }, CancellationToken);
    await _client.PostAsJsonAsync("/user/create",
      new { email = $"{prefix}-s@example.com", password = "Passw0rd!", fullName = $"{prefix} Student", role = "Student" }, CancellationToken);

    HttpResponseMessage page = await _client.GetAsync($"/user/page?role=Teacher&search={prefix}&page=1&pageSize=10", CancellationToken);
    PagedResult<UserResponse>? teachers = await page.ReadAsync<PagedResult<UserResponse>>(CancellationToken);

    UserResponse teacher = Assert.Single(teachers!.Items);
    Assert.Equal(UserRole.Teacher, teacher.Role);
    Assert.Equal(1, teachers.TotalCount);
  }

  private async Task<StudentDto> CreateStudentAsync(string name, string email)
  {
    HttpResponseMessage response = await _client.PostAsJsonAsync("/student/create", new { name, email }, CancellationToken);
    return (await response.ReadAsync<StudentDto>(CancellationToken))!;
  }

  private async Task<int> CreateCourseAsync()
  {
    HttpResponseMessage response = await _client.PostAsJsonAsync("/course/create",
      new { code = $"M-{Guid.NewGuid():N}"[..20], title = "Merge course", capacity = 10 }, CancellationToken);
    return (await response.ReadAsync<CourseResponse>(CancellationToken))!.Id;
  }
}

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize)
{
  public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
