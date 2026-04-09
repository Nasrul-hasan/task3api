using System.Numerics;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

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