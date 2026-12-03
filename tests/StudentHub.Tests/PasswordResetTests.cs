using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudentHub.Auth;
using StudentHub.Data;
using StudentHub.Models;

namespace StudentHub.Tests;

public class PasswordResetTests(StudentsApiFactory factory) : IClassFixture<StudentsApiFactory>
{
  private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

  private RecordingPasswordResetSender Sender => factory.Services.GetRequiredService<RecordingPasswordResetSender>();

  [Fact]
  public async Task ForgotPassword_ReturnsOk_ForUnknownEmail_AndSendsNothing()
  {
    HttpResponseMessage response = await factory.CreateClientAs(null).PostAsJsonAsync("/auth/forgot-password",
      new { email = $"nobody-{Guid.NewGuid():N}@example.com" }, CancellationToken);

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    Assert.DoesNotContain(Sender.Sent, message => message.Email.StartsWith("nobody-", StringComparison.Ordinal));
  }

  [Fact]
  public async Task ForgotPassword_ReturnsOk_ForKnownEmail_AndSendsAToken()
  {
    string email = await CreateUserAsync("Original!Pass1");

    HttpResponseMessage response = await factory.CreateClientAs(null).PostAsJsonAsync("/auth/forgot-password", new { email }, CancellationToken);

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    Assert.False(string.IsNullOrEmpty(Sender.LastTokenFor(email)));
  }

  [Fact]
  public async Task ResetPassword_SetsNewPassword_AndRetiresOldOne()
  {
    string email = await CreateUserAsync("Original!Pass1");
    await factory.CreateClientAs(null).PostAsJsonAsync("/auth/forgot-password", new { email }, CancellationToken);
    string token = Sender.LastTokenFor(email)!;

    HttpResponseMessage reset = await factory.CreateClientAs(null).PostAsJsonAsync("/auth/reset-password",
      new { token, newPassword = "Brand!New2026" }, CancellationToken);
    HttpResponseMessage oldLogin = await Login(email, "Original!Pass1");
    HttpResponseMessage newLogin = await Login(email, "Brand!New2026");

    Assert.Equal(HttpStatusCode.NoContent, reset.StatusCode);
    Assert.Equal(HttpStatusCode.Unauthorized, oldLogin.StatusCode);
    Assert.Equal(HttpStatusCode.OK, newLogin.StatusCode);
  }

  [Fact]
  public async Task ResetPassword_LinkCanBeUsedOnlyOnce()
  {
    string email = await CreateUserAsync("Original!Pass1");
    await factory.CreateClientAs(null).PostAsJsonAsync("/auth/forgot-password", new { email }, CancellationToken);
    string token = Sender.LastTokenFor(email)!;
    HttpClient anonymous = factory.CreateClientAs(null);

    HttpResponseMessage first = await anonymous.PostAsJsonAsync("/auth/reset-password", new { token, newPassword = "First!Pass2026" }, CancellationToken);
    HttpResponseMessage second = await anonymous.PostAsJsonAsync("/auth/reset-password", new { token, newPassword = "Second!Pass2026" }, CancellationToken);

    Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
    Assert.Equal(HttpStatusCode.BadRequest, second.StatusCode);
  }

  [Fact]
  public async Task ResetPassword_RejectsExpiredLink()
  {
    string email = await CreateUserAsync("Original!Pass1");
    await factory.CreateClientAs(null).PostAsJsonAsync("/auth/forgot-password", new { email }, CancellationToken);
    string token = Sender.LastTokenFor(email)!;
    string hash = ResetTokens.Hash(token);
    using (IServiceScope scope = factory.Services.CreateScope())
    {
      await scope.ServiceProvider.GetRequiredService<DataContext>().PasswordResetTokens
        .Where(candidate => candidate.TokenHash == hash)
        .ExecuteUpdateAsync(setters => setters.SetProperty(candidate => candidate.ExpiresAt, DateTime.UtcNow.AddMinutes(-1)), CancellationToken);
    }

    HttpResponseMessage response = await factory.CreateClientAs(null).PostAsJsonAsync("/auth/reset-password",
      new { token, newPassword = "Expired!Pass2026" }, CancellationToken);

    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
  }

  [Fact]
  public async Task ResetPassword_RejectsUnknownToken()
  {
    HttpResponseMessage response = await factory.CreateClientAs(null).PostAsJsonAsync("/auth/reset-password",
      new { token = "not-a-real-token", newPassword = "Unknown!Pass2026" }, CancellationToken);

    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
  }

  [Fact]
  public async Task ResetPassword_RejectsShortPassword()
  {
    HttpResponseMessage response = await factory.CreateClientAs(null).PostAsJsonAsync("/auth/reset-password",
      new { token = "anything", newPassword = "short" }, CancellationToken);

    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
  }

  [Fact]
  public async Task ResetToken_IsStoredAsHash_NotPlainText()
  {
    string email = await CreateUserAsync("Original!Pass1");
    await factory.CreateClientAs(null).PostAsJsonAsync("/auth/forgot-password", new { email }, CancellationToken);
    string token = Sender.LastTokenFor(email)!;

    using IServiceScope scope = factory.Services.CreateScope();
    DataContext context = scope.ServiceProvider.GetRequiredService<DataContext>();
    string[] stored = await context.PasswordResetTokens.Select(candidate => candidate.TokenHash).ToArrayAsync(CancellationToken);

    Assert.Contains(ResetTokens.Hash(token), stored);
    Assert.DoesNotContain(token, stored);
  }

  private async Task<string> CreateUserAsync(string password)
  {
    string email = $"reset-{Guid.NewGuid():N}@example.com";
    HttpResponseMessage response = await factory.CreateClientAs(UserRole.Admin).PostAsJsonAsync("/user/create",
      new { email, password, fullName = "Reset Target", role = UserRole.Student.ToString() }, CancellationToken);
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    return email;
  }

  private Task<HttpResponseMessage> Login(string email, string password) =>
    factory.CreateClientAs(null).PostAsJsonAsync("/auth/login", new { email, password }, CancellationToken);
}
