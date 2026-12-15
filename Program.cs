
int GCD(int a, int b)
{
    while (b != 0)
    {
        int temp = b;
        b = a % b;
        a = temp;
    }

    return a;
}

long LCM(int x, int y)
{
    return (long)x / GCD(x, y) * y;
}

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/aamjabir_gmail_com", (string? x, string? y) =>
{
    if (!int.TryParse(x, out int a) ||
        !int.TryParse(y, out int b) ||
        a <= 0 || b <= 0)
        return Results.Text("NaN", "text/plain");

    return Results.Text(
        LCM(a, b).ToString(),
        "text/plain"
    );
});

var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";

app.Run($"http://0.0.0.0:{port}");