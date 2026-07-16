using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        application = "AndroidServer.Benchmark.Api",
        status = "running",
        machine = Environment.MachineName,
        framework = RuntimeInformation.FrameworkDescription,
        operatingSystem = RuntimeInformation.OSDescription,
        architecture = RuntimeInformation.ProcessArchitecture.ToString(),
        processors = Environment.ProcessorCount,
        timestampUtc = DateTime.UtcNow
    });
});

app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        status = "healthy",
        timestampUtc = DateTime.UtcNow
    });
});

app.MapGet("/benchmark/light", () =>
{
    var stopwatch = Stopwatch.StartNew();

    long result = 0;

    for (var i = 0; i < 10_000; i++)
    {
        result += i;
    }

    stopwatch.Stop();

    return Results.Ok(new
    {
        workload = "light",
        iterations = 10_000,
        result,
        processingTimeMs = stopwatch.Elapsed.TotalMilliseconds
    });
});

app.MapGet("/benchmark/cpu", () =>
{
    var stopwatch = Stopwatch.StartNew();

    long result = 0;

    for (var i = 0; i < 10_000_000; i++)
    {
        result += i % 100;
    }

    stopwatch.Stop();

    return Results.Ok(new
    {
        workload = "cpu",
        iterations = 10_000_000,
        result,
        processingTimeMs = stopwatch.Elapsed.TotalMilliseconds
    });
});

app.MapGet("/benchmark/hash", () =>
{
    var stopwatch = Stopwatch.StartNew();

    using var sha256 = SHA256.Create();

    var data = Encoding.UTF8.GetBytes(
        "Android Server Benchmark API");

    byte[] hash = [];

    for (var i = 0; i < 10_000; i++)
    {
        hash = sha256.ComputeHash(data);
    }

    stopwatch.Stop();

    return Results.Ok(new
    {
        workload = "sha256",
        iterations = 10_000,
        hash = Convert.ToHexString(hash),
        processingTimeMs = stopwatch.Elapsed.TotalMilliseconds
    });
});

app.MapGet("/benchmark/memory", () =>
{
    var stopwatch = Stopwatch.StartNew();

    var values = new int[1_000_000];

    for (var i = 0; i < values.Length; i++)
    {
        values[i] = i;
    }

    long result = 0;

    foreach (var value in values)
    {
        result += value;
    }

    stopwatch.Stop();

    return Results.Ok(new
    {
        workload = "memory",
        items = values.Length,
        allocatedBytes = values.Length * sizeof(int),
        result,
        processingTimeMs = stopwatch.Elapsed.TotalMilliseconds
    });
});

app.Run();