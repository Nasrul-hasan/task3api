using System.Numerics;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// 🔥 Render port binding (VERY IMPORTANT)
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
app.Urls.Add($"http://0.0.0.0:{port}");

// ✅ Health check route
app.MapGet("/", () => "Task3Api is running");

// MY  API
app.MapGet("/nasrulhasan2010_gmail_com", (string? x, string? y) =>
{
    if (!BigInteger.TryParse(x, out var a) ||
        !BigInteger.TryParse(y, out var b) ||
        a < 0 || b < 0)
    {
        return Results.Text("NaN", "text/plain");
    }

    if (a == 0 || b == 0)
    {
        return Results.Text("0", "text/plain");
    }

    var gcd = GCD(a, b);
    var lcm = (a / gcd) * b;

    return Results.Text(lcm.ToString(), "text/plain");
});

app.Run();

static BigInteger GCD(BigInteger a, BigInteger b)
{
    while (b != 0)
    {
        var t = b;
        b = a % b;
        a = t;
    }
    return a;
}