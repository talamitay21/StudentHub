using System.Net;
using StudentHub.Models;
using StudentHub.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace StudentHub.Tests;

public class ApplicationTests(StudentsApiFactory factory) : IClassFixture<StudentsApiFactory>
{
  private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

  [Fact]
  public void Migrations_MatchTheModel()
  {
    using IServiceScope scope = factory.Services.CreateScope();
    DataContext context = scope.ServiceProvider.GetRequiredService<DataContext>();

    Assert.False(context.Database.HasPendingModelChanges(), "The EF Core model has changes that are not in a migration.");
  }

  [Fact]
  public async Task Health_ReportsHealthy()
  {
    string health = await factory.CreateClientAs(UserRole.Admin).GetStringAsync("/health", CancellationToken);

    Assert.Equal("Healthy", health);
  }

  [Fact]
  public async Task Root_RedirectsToSwaggerUi()
  {
    HttpClient client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    HttpResponseMessage response = await client.GetAsync("/", CancellationToken);

    Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    Assert.Equal("/swagger/index.html", response.Headers.Location?.OriginalString);
  }

  [Fact]
  public async Task Swagger_DescribesEveryStudentEndpoint()
  {
    string swagger = await factory.CreateClientAs(UserRole.Admin).GetStringAsync("/swagger/v1/swagger.json", CancellationToken);

    foreach (string path in new[] { "get-all", "get-by-id", "get-by-name", "create", "update", "delete" })
    {
      Assert.Contains($"\"/student/{path}\"", swagger);
    }
  }
}
