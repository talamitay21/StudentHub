using System.Net;
using StudentHub.Models;
using System.Net.Http.Json;

namespace StudentHub.Tests;

/// <summary>
/// Read-only tests against the seeded demo dataset
/// </summary>
public class StudentQueryTests(StudentsApiFactory factory) : IClassFixture<StudentsApiFactory>
{
  private readonly HttpClient _client = factory.CreateClientAs(UserRole.Admin);

  private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

  [Fact]
  public async Task GetAll_ReturnsSeededStudentsOrderedByName()
  {
    List<StudentDto>? students = await _client.GetFromJsonAsync<List<StudentDto>>("/student/get-all", CancellationToken);

    Assert.NotNull(students);
    // The demo student account is a student too, so it appears in the list
    Assert.Equal(["Alan Ford", "Anitta Goldman", "Demo Student", "Jim Beam", "Suzanne White", "Tonny Blatt"], students.Select(s => s.Name));
  }

  [Fact]
  public async Task GetById_ReturnsStudent()
  {
    List<StudentDto>? byName = await _client.GetFromJsonAsync<List<StudentDto>>("/student/get-by-name?name=Tonny%20Blatt", CancellationToken);
    StudentDto expected = Assert.Single(byName!);

    StudentDto? student = await _client.GetFromJsonAsync<StudentDto>($"/student/get-by-id?id={expected.Id}", CancellationToken);

    Assert.Equal(new StudentDto(expected.Id, "Tonny Blatt", "Str. 1c", "tony@gmail.com", new DateTime(1991, 10, 7), true), student);
  }

  [Fact]
  public async Task GetById_ReturnsNotFoundProblem_WhenStudentDoesNotExist()
  {
    HttpResponseMessage response = await _client.GetAsync("/student/get-by-id?id=999", CancellationToken);

    Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
  }

  [Fact]
  public async Task GetByName_ReturnsMatchingStudents()
  {
    List<StudentDto>? students = await _client.GetFromJsonAsync<List<StudentDto>>("/student/get-by-name?name=Alan%20Ford", CancellationToken);

    StudentDto student = Assert.Single(students!);
    Assert.Equal("alan@gmail.com", student.Email);
  }

  [Fact]
  public async Task GetByName_ReturnsNotFound_WhenNoStudentHasTheName()
  {
    HttpResponseMessage response = await _client.GetAsync("/student/get-by-name?name=Nobody", CancellationToken);

    Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
  }

  [Fact]
  public async Task GetByName_ReturnsBadRequest_WhenNameIsMissing()
  {
    HttpResponseMessage response = await _client.GetAsync("/student/get-by-name", CancellationToken);

    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
  }
}
