using System.Net;
using System.Net.Http.Json;
using StudentHub.Models;

namespace StudentHub.Tests;

public class UserEndpointTests(StudentsApiFactory factory) : IClassFixture<StudentsApiFactory>
{
  private readonly HttpClient _client = factory.CreateClientAs(UserRole.Admin);

  private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

  [Fact]
  public async Task Create_ReturnsUser_WithRequestedRole()
  {
    HttpResponseMessage response = await _client.PostAsJsonAsync("/user/create",
      new { email = "teacher.one@example.com", password = "Passw0rd!", fullName = "Teresa One", role = "Teacher" }, CancellationToken);

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    UserResponse? user = await response.ReadAsync<UserResponse>(CancellationToken);
    Assert.NotNull(user);
    Assert.Equal(new UserResponse(user.Id, "teacher.one@example.com", "Teresa One", UserRole.Teacher), user);
  }

  [Fact]
  public async Task Create_DefaultsToStudentRole()
  {
    HttpResponseMessage response = await _client.PostAsJsonAsync("/user/create",
      new { email = "default.role@example.com", password = "Passw0rd!", fullName = "Default Role" }, CancellationToken);

    UserResponse? user = await response.ReadAsync<UserResponse>(CancellationToken);
    Assert.Equal(UserRole.Student, user!.Role);
  }

  [Fact]
  public async Task Create_ReturnsConflict_ForDuplicateEmail()
  {
    await _client.PostAsJsonAsync("/user/create", new { email = "dupe@example.com", password = "Passw0rd!", fullName = "First Dupe" }, CancellationToken);

    HttpResponseMessage response = await _client.PostAsJsonAsync("/user/create",
      new { email = "dupe@example.com", password = "Passw0rd!", fullName = "Second Dupe" }, CancellationToken);

    Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
  }

  [Fact]
  public async Task Create_ReturnsValidationProblem_ForInvalidEmail()
  {
    HttpResponseMessage response = await _client.PostAsJsonAsync("/user/create",
      new { email = "not-an-email", password = "Passw0rd!", fullName = "Bad Email" }, CancellationToken);

    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
  }

  [Fact]
  public async Task GetAll_FiltersByRole()
  {
    string suffix = Guid.NewGuid().ToString("N")[..8];
    await _client.PostAsJsonAsync("/user/create", new { email = $"admin-{suffix}@example.com", password = "Passw0rd!", fullName = "Admin User", role = "Admin" }, CancellationToken);

    HttpResponseMessage response = await _client.GetAsync("/user/get-all?role=Admin", CancellationToken);
    IReadOnlyList<UserResponse>? admins = await response.ReadAsync<IReadOnlyList<UserResponse>>(CancellationToken);

    Assert.NotNull(admins);
    Assert.All(admins, user => Assert.Equal(UserRole.Admin, user.Role));
    Assert.Contains(admins, user => user.Email == $"admin-{suffix}@example.com");
  }

  [Fact]
  public async Task GetById_ReturnsNotFound_ForUnknownId()
  {
    HttpResponseMessage response = await _client.GetAsync("/user/get-by-id?id=999999", CancellationToken);

    Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
  }


  [Fact]
  public async Task ChangeRole_UpdatesAnotherUsersRole()
  {
    UserResponse created = (await (await _client.PostAsJsonAsync("/user/create",
      new { email = $"role-{Guid.NewGuid():N}@example.com", password = "Passw0rd!", fullName = "Role Target" }, CancellationToken))
      .ReadAsync<UserResponse>(CancellationToken))!;

    HttpResponseMessage response = await _client.PutAsJsonAsync("/user/change-role",
      new { id = created.Id, role = "Teacher" }, CancellationToken);

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    UserResponse? updated = await response.ReadAsync<UserResponse>(CancellationToken);
    Assert.Equal(UserRole.Teacher, updated!.Role);
  }

  [Fact]
  public async Task ChangeRole_RejectsChangingOwnRole()
  {
    HttpResponseMessage response = await _client.PutAsJsonAsync("/user/change-role",
      new { id = factory.DemoUserId(UserRole.Admin), role = "Student" }, CancellationToken);

    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
  }
}
