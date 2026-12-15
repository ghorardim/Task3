
using System.Numerics;

BigInteger GCD(BigInteger a, BigInteger b)
{
    return BigInteger.GreatestCommonDivisor(a, b);
}

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/aamjabir_gmail_com", (string? x, string? y) =>
{
    if (string.IsNullOrEmpty(x) ||
        string.IsNullOrEmpty(y) ||
        !x.All(c => c >= '0' && c <= '9') ||
        !y.All(c => c >= '0' && c <= '9') ||
        !BigInteger.TryParse(x, out var a) ||
        !BigInteger.TryParse(y, out var b) ||
        a <= 0 || b <= 0)
    {
        return Results.Text("NaN", "text/plain");
    }

    var lcm = (a / GCD(a, b)) * b;

    return Results.Text(lcm.ToString(), "text/plain");
});

var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
app.Run($"http://0.0.0.0:{port}");
