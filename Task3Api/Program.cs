using System.Numerics;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";

app.MapGet("/", () => Results.Text("Task3Api is running", "text/plain"));

app.MapGet("/nasrulhasan2010_gmail_com", (string? x, string? y) =>
{
    if (string.IsNullOrEmpty(x) || string.IsNullOrEmpty(y))
        return Results.Text("NaN", "text/plain");

    if (!x.All(c => c >= '0' && c <= '9') || !y.All(c => c >= '0' && c <= '9'))
        return Results.Text("NaN", "text/plain");

    var a = BigInteger.Parse(x);
    var b = BigInteger.Parse(y);

    if (a == 0 || b == 0)
        return Results.Text("0", "text/plain");

    var gcd = BigInteger.GreatestCommonDivisor(a, b);
    var lcm = (a / gcd) * b;

    return Results.Text(lcm.ToString(), "text/plain");
});

app.Run($"http://0.0.0.0:{port}");