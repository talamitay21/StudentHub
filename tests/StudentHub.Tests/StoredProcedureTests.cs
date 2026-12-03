using System.Data;
using System.Net;
using System.Net.Http.Json;
using Microsoft.Data.SqlClient;
using StudentHub.Models;

namespace StudentHub.Tests;

public class StoredProcedureTests(StudentsApiFactory factory) : IClassFixture<StudentsApiFactory>
{
  private readonly HttpClient _client = factory.CreateClientAs(UserRole.Admin);

  private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

  [Fact]
  public async Task Enroll_UnderConcurrency_AdmitsNoMoreStudentsThanCapacity()
  {
    const int capacity = 3;
    const int requests = 10;
    int courseId = (await (await _client.PostAsJsonAsync("/course/create",
      new { code = $"CC-{Guid.NewGuid():N}"[..20], title = "Contended", capacity }, CancellationToken)).ReadAsync<CourseResponse>(CancellationToken))!.Id;
    List<int> students = [];
    for (int i = 0; i < requests; i++)
    {
      UserResponse user = (await (await _client.PostAsJsonAsync("/user/create",
        new { email = $"contend{i}-{Guid.NewGuid():N}@example.com", password = "Passw0rd!", fullName = $"Contender {i}" }, CancellationToken)).ReadAsync<UserResponse>(CancellationToken))!;
      students.Add(user.Id);
    }

    HttpStatusCode[] statuses = await Task.WhenAll(students.Select(studentId =>
      _client.PostAsJsonAsync("/enrollment/enroll", new { studentId, courseId }, CancellationToken).ContinueWith(t => t.Result.StatusCode, TaskScheduler.Default)));

    Assert.Equal(capacity, statuses.Count(s => s == HttpStatusCode.OK));
    Assert.Equal(requests - capacity, statuses.Count(s => s == HttpStatusCode.Conflict));
    CourseResponse? course = await (await _client.GetAsync($"/course/get-by-id?id={courseId}", CancellationToken)).ReadAsync<CourseResponse>(CancellationToken);
    Assert.Equal(capacity, course!.EnrolledCount);
  }

  [Fact]
  public async Task SearchUsers_Pages_AndReturnsTotalCount()
  {
    string prefix = "Pagerx" + Guid.NewGuid().ToString("N")[..6];
    for (int i = 0; i < 5; i++)
    {
      await _client.PostAsJsonAsync("/user/create", new { email = $"{prefix}-{i}-{Guid.NewGuid():N}@example.com", password = "Passw0rd!", fullName = $"{prefix} {i}" }, CancellationToken);
    }

    await using SqlConnection connection = new(factory.ConnectionString);
    await connection.OpenAsync(CancellationToken);
    await using SqlCommand command = new("dbo.usp_SearchUsers", connection) { CommandType = CommandType.StoredProcedure };
    command.Parameters.AddWithValue("@Search", prefix);
    command.Parameters.AddWithValue("@Page", 2);
    command.Parameters.AddWithValue("@PageSize", 2);
    SqlParameter total = new("@TotalCount", SqlDbType.Int) { Direction = ParameterDirection.Output };
    command.Parameters.Add(total);

    List<string> names = [];
    await using (SqlDataReader reader = await command.ExecuteReaderAsync(CancellationToken))
    {
      while (await reader.ReadAsync(CancellationToken))
      {
        names.Add(reader.GetString(2));
      }
    }

    Assert.Equal(5, (int)total.Value!);
    Assert.Equal(2, names.Count);
    Assert.Equal([$"{prefix} 2", $"{prefix} 3"], names.Order());
  }
}
