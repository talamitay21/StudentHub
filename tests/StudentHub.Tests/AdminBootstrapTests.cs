using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudentHub.Auth;
using StudentHub.Data;
using StudentHub.Models;

namespace StudentHub.Tests;

/// <summary>
/// Each test uses its own database, because the bootstrap changes which administrators exist
/// </summary>
public class AdminBootstrapTests
{
  private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

  [Fact]
  public async Task CreatesFirstAdmin_WhenNoneExists_AndItCanSignIn()
  {
    await using StudentsApiFactory factory = new();
    _ = factory.CreateClient();
    await RemoveAllAdminsAsync(factory);

    BootstrapResult result = await BootstrapAsync(factory, "owner@example.com", "Owner!Pass2026", "Site Owner");
    HttpResponseMessage login = await factory.CreateClientAs(null).PostAsJsonAsync("/auth/login",
      new { email = "owner@example.com", password = "Owner!Pass2026" }, CancellationToken);

    Assert.Equal(BootstrapResult.Created, result);
    Assert.Equal(HttpStatusCode.OK, login.StatusCode);
  }

  [Fact]
  public async Task DoesNothing_WhenAnAdminAlreadyExists()
  {
    await using StudentsApiFactory factory = new();
    _ = factory.CreateClient();
    await RemoveAllAdminsAsync(factory);
    await BootstrapAsync(factory, "first@example.com", "First!Pass2026", null);

    BootstrapResult second = await BootstrapAsync(factory, "second@example.com", "Second!Pass2026", null);

    Assert.Equal(BootstrapResult.AlreadyExists, second);
    using IServiceScope scope = factory.Services.CreateScope();
    DataContext context = scope.ServiceProvider.GetRequiredService<DataContext>();
    Assert.False(await context.Users.AnyAsync(user => user.Email == "second@example.com", CancellationToken));
  }

  [Fact]
  public async Task ReportsNotConfigured_WhenNoAdminExistsAndNoCredentialsGiven()
  {
    await using StudentsApiFactory factory = new();
    _ = factory.CreateClient();
    await RemoveAllAdminsAsync(factory);

    BootstrapResult result = await BootstrapAsync(factory, null, null, null);

    Assert.Equal(BootstrapResult.NotConfigured, result);
  }

  [Fact]
  public async Task RejectsShortPassword()
  {
    await using StudentsApiFactory factory = new();
    _ = factory.CreateClient();
    await RemoveAllAdminsAsync(factory);

    await Assert.ThrowsAsync<InvalidOperationException>(() => BootstrapAsync(factory, "short@example.com", "tooshort", null));
  }

  private static async Task RemoveAllAdminsAsync(StudentsApiFactory factory)
  {
    using IServiceScope scope = factory.Services.CreateScope();
    DataContext context = scope.ServiceProvider.GetRequiredService<DataContext>();
    await context.Users.Where(user => user.Role == UserRole.Admin).ExecuteDeleteAsync(CancellationToken);
  }

  private static async Task<BootstrapResult> BootstrapAsync(StudentsApiFactory factory, string? email, string? password, string? fullName)
  {
    using IServiceScope scope = factory.Services.CreateScope();
    DataContext context = scope.ServiceProvider.GetRequiredService<DataContext>();
    return await AdminBootstrap.EnsureAdminAsync(context, email, password, fullName, CancellationToken);
  }
}
