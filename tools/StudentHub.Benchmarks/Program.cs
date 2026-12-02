using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Json;
using Microsoft.Data.SqlClient;

// Measures the same SQL Server queries before and after the performance indexes are added.
// Usage:  dotnet run --project tools/StudentHub.Benchmarks -- --phase before|after
//         dotnet run --project tools/StudentHub.Benchmarks -- --render
// Every run writes docs/benchmark-results/<phase>.json with the raw measured timings.
// --render rebuilds docs/benchmarks.md from those files.

const int WarmupRuns = 3;
const int MeasuredRuns = 30;

string repoRoot = FindRepoRoot();
string resultsDir = Path.Combine(repoRoot, "docs", "benchmark-results");
string connectionString = Environment.GetEnvironmentVariable("STUDENTHUB_CONNECTION")
  ?? "Server=localhost,1433;Database=StudentHub;User Id=sa;Password=StudentHub!Dev2026;TrustServerCertificate=True;Encrypt=False";

if (args.Length == 1 && args[0] == "--render")
{
  RenderMarkdown(resultsDir, Path.Combine(repoRoot, "docs", "benchmarks.md"));
  return;
}

if (args.Length != 2 || args[0] != "--phase")
{
  Console.Error.WriteLine("Usage: --phase before|after  |  --render");
  return;
}

string phase = args[1];
Directory.CreateDirectory(resultsDir);

// Parameter values are fixed so that every run of the benchmark does the same work
BenchmarkQuery[] queries =
[
  new("Users: role + name prefix search (usp_SearchUsers, page 1)",
    "EXEC dbo.usp_SearchUsers @Role = N'Teacher', @Search = N'Ma', @Page = 1, @PageSize = 20",
    "usp"),
  new("Users: name prefix search across roles (usp_SearchUsers, page 1)",
    "EXEC dbo.usp_SearchUsers @Search = N'Sofia', @Page = 1, @PageSize = 20",
    "usp"),
  new("Enrollments: students of one course, ordered by name",
    """
    SELECT e.Id, e.StudentId, u.FullName, e.EnrolledOn
    FROM dbo.Enrollments AS e
    JOIN dbo.Users AS u ON u.Id = e.StudentId
    WHERE e.CourseId = 1000
    ORDER BY u.FullName
    """, "select"),
  new("Courses: enrolled count per course (full catalogue)",
    """
    SELECT c.Id, c.Code, COUNT(e.Id) AS EnrolledCount
    FROM dbo.Courses AS c
    LEFT JOIN dbo.Enrollments AS e ON e.CourseId = c.Id
    GROUP BY c.Id, c.Code
    ORDER BY c.Code
    """, "select"),
  new("Courses: courses taught by one teacher",
    "SELECT Id, Code, Title FROM dbo.Courses WHERE TeacherId = 2000",
    "select"),
  new("Enrollments: courses of one student (control, unique index)",
    "SELECT CourseId, EnrolledOn FROM dbo.Enrollments WHERE StudentId = 50000",
    "select"),
];

string indexes = await ReadIndexesAsync(connectionString);
List<QueryResult> results = [];
foreach (BenchmarkQuery query in queries)
{
  List<double> times = [];
  int rows = 0;
  for (int run = 0; run < WarmupRuns + MeasuredRuns; run++)
  {
    (double ms, int count) = await ExecuteAsync(connectionString, query.Sql);
    rows = count;
    if (run >= WarmupRuns)
    {
      times.Add(ms);
    }
  }
  times.Sort();
  results.Add(new QueryResult(query.Name, rows, Median(times), Percentile(times, 0.95), times[0], times[^1]));
  Console.WriteLine($"{query.Name}: median {Median(times):F2} ms, p95 {Percentile(times, 0.95):F2} ms, rows {rows}");
}

PhaseResult phaseResult = new(phase, DateTime.UtcNow, WarmupRuns, MeasuredRuns, await CountRowsAsync(connectionString), indexes, results);
string path = Path.Combine(resultsDir, $"{phase}.json");
await File.WriteAllTextAsync(path, JsonSerializer.Serialize(phaseResult, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Wrote {path}");

static async Task<(double ms, int rows)> ExecuteAsync(string connectionString, string sql)
{
  await using SqlConnection connection = new(connectionString);
  await connection.OpenAsync();
  await using SqlCommand command = new(sql, connection) { CommandTimeout = 120 };
  Stopwatch watch = Stopwatch.StartNew();
  await using SqlDataReader reader = await command.ExecuteReaderAsync(CommandBehavior.Default);
  int rows = 0;
  while (await reader.ReadAsync())
  {
    rows++;
  }
  watch.Stop();
  return (watch.Elapsed.TotalMilliseconds, rows);
}

static async Task<string> ReadIndexesAsync(string connectionString)
{
  const string sql = """
    SELECT OBJECT_NAME(i.object_id) + '.' + i.name
    FROM sys.indexes AS i
    WHERE i.object_id IN (OBJECT_ID('dbo.Users'), OBJECT_ID('dbo.Courses'), OBJECT_ID('dbo.Enrollments'))
      AND i.type > 0
    ORDER BY 1
    """;
  await using SqlConnection connection = new(connectionString);
  await connection.OpenAsync();
  await using SqlCommand command = new(sql, connection);
  await using SqlDataReader reader = await command.ExecuteReaderAsync();
  List<string> names = [];
  while (await reader.ReadAsync())
  {
    names.Add(reader.GetString(0));
  }
  return string.Join(", ", names);
}

static async Task<string> CountRowsAsync(string connectionString)
{
  await using SqlConnection connection = new(connectionString);
  await connection.OpenAsync();
  await using SqlCommand command = new("SELECT (SELECT COUNT(*) FROM dbo.Users), (SELECT COUNT(*) FROM dbo.Courses), (SELECT COUNT(*) FROM dbo.Enrollments)", connection);
  await using SqlDataReader reader = await command.ExecuteReaderAsync();
  await reader.ReadAsync();
  return $"Users {reader.GetInt32(0):N0}, Courses {reader.GetInt32(1):N0}, Enrollments {reader.GetInt32(2):N0}";
}

static double Median(List<double> sorted) => Percentile(sorted, 0.5);

static double Percentile(List<double> sorted, double p)
{
  int index = (int)Math.Ceiling(p * sorted.Count) - 1;
  return sorted[Math.Clamp(index, 0, sorted.Count - 1)];
}

static string FindRepoRoot()
{
  DirectoryInfo? dir = new(AppContext.BaseDirectory);
  while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "StudentHub.sln")))
  {
    dir = dir.Parent;
  }
  return dir?.FullName ?? throw new InvalidOperationException("StudentHub.sln not found above the benchmark binary.");
}

static void RenderMarkdown(string resultsDir, string outputPath)
{
  PhaseResult? before = ReadPhase(resultsDir, "before");
  PhaseResult? after = ReadPhase(resultsDir, "after");
  StringBuilder sb = new();
  sb.AppendLine("# StudentHub SQL Server benchmarks");
  sb.AppendLine();
  sb.AppendLine("Measured by `tools/StudentHub.Benchmarks`. Each query runs 3 warm-up and 30 measured times on SQL Server 2022 (Docker, local).");
  sb.AppendLine("Times are client-side wall-clock milliseconds, including reading all rows. Lower is better.");
  sb.AppendLine();
  if (before is null || after is null)
  {
    sb.AppendLine("Both phases have not been measured yet.");
  }
  else
  {
    sb.AppendLine($"Data set (both phases): {before.Data}.");
    sb.AppendLine();
    sb.AppendLine("| Query | Rows | Before median (ms) | Before p95 (ms) | After median (ms) | After p95 (ms) | Median change |");
    sb.AppendLine("|---|---:|---:|---:|---:|---:|---:|");
    foreach (QueryResult b in before.Results)
    {
      QueryResult a = after.Results.First(r => r.Name == b.Name);
      double change = (a.MedianMs - b.MedianMs) / b.MedianMs * 100;
      sb.AppendLine($"| {b.Name} | {b.Rows:N0} | {b.MedianMs:F2} | {b.P95Ms:F2} | {a.MedianMs:F2} | {a.P95Ms:F2} | {change:+0.0;-0.0}% |");
    }
    sb.AppendLine();
    sb.AppendLine("Indexes before: " + before.Indexes);
    sb.AppendLine();
    sb.AppendLine("Indexes after: " + after.Indexes);
    sb.AppendLine();
    sb.AppendLine($"Measured at (UTC): before {before.MeasuredAtUtc:yyyy-MM-dd HH:mm}, after {after.MeasuredAtUtc:yyyy-MM-dd HH:mm}.");
  }
  File.WriteAllText(outputPath, sb.ToString());
  Console.WriteLine($"Wrote {outputPath}");
}

static PhaseResult? ReadPhase(string resultsDir, string phase)
{
  string path = Path.Combine(resultsDir, $"{phase}.json");
  return File.Exists(path) ? JsonSerializer.Deserialize<PhaseResult>(File.ReadAllText(path)) : null;
}

internal sealed record BenchmarkQuery(string Name, string Sql, string Kind);

internal sealed record QueryResult(string Name, int Rows, double MedianMs, double P95Ms, double MinMs, double MaxMs);

internal sealed record PhaseResult(string Phase, DateTime MeasuredAtUtc, int WarmupRuns, int MeasuredRuns, string Data, string Indexes, List<QueryResult> Results);
