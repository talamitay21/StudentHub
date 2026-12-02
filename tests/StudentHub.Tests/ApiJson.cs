using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StudentHub.Tests;

/// <summary>
/// JSON options matching the API: enums are sent and received as names
/// </summary>
internal static class ApiJson
{
  public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
  {
    Converters = { new JsonStringEnumConverter() }
  };

  public static Task<T?> ReadAsync<T>(this HttpResponseMessage response, CancellationToken cancellationToken) =>
    response.Content.ReadFromJsonAsync<T>(Options, cancellationToken);
}
