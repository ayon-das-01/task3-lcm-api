using System.Numerics;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var port = Environment.GetEnvironmentVariable("PORT") ?? "5271";
app.Urls.Add($"http://0.0.0.0:{port}");

const string emailSlug = "ayondas_ayon120_gmail_com";
var naturalRegex = new Regex("^[1-9][0-9]*$", RegexOptions.Compiled);

static BigInteger Gcd(BigInteger a, BigInteger b)
{
    while (b != BigInteger.Zero)
    {
        BigInteger temp = b;
        b = a % b;
        a = temp;
    }
    return a;
}

static BigInteger Lcm(BigInteger a, BigInteger b)
{
    return (a / Gcd(a, b)) * b;
}

bool TryParseNatural(string? raw, out BigInteger value)
{
    value = BigInteger.Zero;
    if (string.IsNullOrWhiteSpace(raw))
        return false;

    string trimmed = raw.Trim();
    if (!naturalRegex.IsMatch(trimmed))
        return false;

    return BigInteger.TryParse(trimmed, out value) && value >= BigInteger.One;
}

// Matches any path ending with your email slug, e.g. /app/md_smith2_m_srv_com
app.MapGet("/{**path}", (string? path, HttpRequest request) =>
{
    if (string.IsNullOrEmpty(path) || !path.EndsWith(emailSlug, StringComparison.Ordinal))
        return Results.NotFound();

    string? rawX = request.Query["x"].FirstOrDefault();
    string? rawY = request.Query["y"].FirstOrDefault();

    if (!TryParseNatural(rawX, out BigInteger x) || !TryParseNatural(rawY, out BigInteger y))
        return Results.Text("NaN", "text/plain; charset=utf-8");

    BigInteger lcm = Lcm(x, y);
    return Results.Text(lcm.ToString(), "text/plain; charset=utf-8");
});

app.Run();
