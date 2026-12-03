using System.Net;
using StudentHub.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace StudentHub.Tests;

/// <summary>
/// Tests that change data. Each test works on students it creates itself, so the tests do not depend on each other.
/// </summary>
public class StudentCommandTests(StudentsApiFactory factory) : IClassFixture<StudentsApiFactory>
{
  private readonly HttpClient _client = factory.CreateClientAs(UserRole.Admin);

  private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

  [Fact]
  public async Task Create_StoresEveryFieldInItsOwnColumn()
  {
    // Address and Email used to be swapped
    StudentDto created = await CreateAsync(new { name = "Grace Hopper", address = "Main St 1", email = "grace@example.com", dateOfBirth = "1906-12-09" });

    StudentDto? stored = await _client.GetFromJsonAsync<StudentDto>($"/student/get-by-id?id={created.Id}", CancellationToken);
    Assert.Equal(new StudentDto(created.Id, "Grace Hopper", "Main St 1", "grace@example.com", new DateTime(1906, 12, 9), true), stored);
  }

  [Fact]
  public async Task Create_Succeeds_WithoutAddress()
  {
    // Used to fail with 500, because the missing address ended up in the required Email column
    StudentDto created = await CreateAsync(new { name = "Ada Lovelace", email = "ada@example.com" });

    Assert.Null(created.Address);
    Assert.Equal("ada@example.com", created.Email);
  }

  [Fact]
  public async Task Create_ReturnsValidationProblem_WhenRequestIsInvalid()
  {
    HttpResponseMessage response = await _client.PostAsJsonAsync("/student/create", new { name = "X", email = "not-an-email" }, CancellationToken);

    Dictionary<string, string[]> errors = await ReadValidationErrorsAsync(response);
    Assert.Equal(["Email", "Name"], errors.Keys.Order());
  }

  [Fact]
  public async Task Update_ChangesStudent()
  {
    StudentDto created = await CreateAsync(new { name = "Linus Old", email = "old@example.com" });

    HttpResponseMessage response = await _client.PutAsJsonAsync("/student/update",
      new { id = created.Id, name = "Linus New", address = "New St 2", email = "new@example.com", active = false }, CancellationToken);

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    StudentDto? stored = await _client.GetFromJsonAsync<StudentDto>($"/student/get-by-id?id={created.Id}", CancellationToken);
    Assert.Equal(new StudentDto(created.Id, "Linus New", "New St 2", "new@example.com", null, false), stored);
  }

  [Fact]
  public async Task Update_ReturnsValidationProblem_AndKeepsStudent_WhenRequestIsInvalid()
  {
    // Update used to skip validation and save an empty name and an invalid email
    StudentDto created = await CreateAsync(new { name = "Valid Name", email = "valid@example.com" });

    HttpResponseMessage response = await _client.PutAsJsonAsync("/student/update", new { id = created.Id, name = "", email = "bad" }, CancellationToken);

    Dictionary<string, string[]> errors = await ReadValidationErrorsAsync(response);
    Assert.Equal(["Email", "Name"], errors.Keys.Order());
    StudentDto? stored = await _client.GetFromJsonAsync<StudentDto>($"/student/get-by-id?id={created.Id}", CancellationToken);
    Assert.Equal(created, stored);
  }

  [Fact]
  public async Task Update_ReturnsNotFound_WhenStudentDoesNotExist()
  {
    HttpResponseMessage response = await _client.PutAsJsonAsync("/student/update", new { id = 999_999, name = "Nobody", email = "nobody@example.com" }, CancellationToken);

    Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    Assert.DoesNotContain("Exception", await response.Content.ReadAsStringAsync(CancellationToken));
  }

  [Fact]
  public async Task Delete_RemovesStudent()
  {
    StudentDto created = await CreateAsync(new { name = "Short Lived", email = "short@example.com" });

    HttpResponseMessage response = await _client.DeleteAsync($"/student/delete?id={created.Id}", CancellationToken);

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    HttpResponseMessage lookup = await _client.GetAsync($"/student/get-by-id?id={created.Id}", CancellationToken);
    Assert.Equal(HttpStatusCode.NotFound, lookup.StatusCode);
  }

  [Fact]
  public async Task Delete_ReturnsNotFound_WhenStudentDoesNotExist()
  {
    HttpResponseMessage response = await _client.DeleteAsync("/student/delete?id=999999", CancellationToken);

    Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
  }

  [Fact]
  public async Task GetByName_ReturnsEveryStudent_WhenNamesAreShared()
  {
    // Used to fail, because the query expected at most one student per name
    StudentDto first = await CreateAsync(new { name = "John Smith", email = "john1@example.com" });
    StudentDto second = await CreateAsync(new { name = "John Smith", email = "john2@example.com" });

    List<StudentDto>? students = await _client.GetFromJsonAsync<List<StudentDto>>("/student/get-by-name?name=John%20Smith", CancellationToken);

    Assert.Equal([first.Id, second.Id], students!.Select(s => s.Id));
  }

  private async Task<StudentDto> CreateAsync(object request)
  {
    HttpResponseMessage response = await _client.PostAsJsonAsync("/student/create", request, CancellationToken);
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    StudentDto? student = await response.Content.ReadFromJsonAsync<StudentDto>(CancellationToken);
    Assert.NotNull(student);
    Assert.True(student.Id > 0);
    return student;
  }

  private static async Task<Dictionary<string, string[]>> ReadValidationErrorsAsync(HttpResponseMessage response)
  {
    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    using JsonDocument problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync(CancellationToken));
    return problem.RootElement.GetProperty("errors").Deserialize<Dictionary<string, string[]>>()!;
  }
}
