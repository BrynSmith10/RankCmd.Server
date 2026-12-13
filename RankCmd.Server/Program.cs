using RankCmd.Server.ChessCom.Services;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.HttpOverrides;
using RankCmd.Server.Email.Services;
using RankCmd.Server.Riot.LeagueOfLegends.Services;
using RankCmd.Server.Riot.Player.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// In production, requests arrive through a Cloudflare Tunnel, so the TCP peer is
// cloudflared, not the visitor. Cloudflare puts the visitor's real IP in
// CF-Connecting-IP; use it as RemoteIpAddress so per-IP rate limiting and logs work.
// Trusting any sender is safe only because the host port is bound to 127.0.0.1 (see
// compose.yaml): the tunnel is the only way in from outside this machine.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.ForwardedForHeaderName = "CF-Connecting-IP";
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddControllers();

// The site (rankcmd.com, a different origin) calls the API from the browser for "Check player". Without CORS
// headers the browser hides every response, including 404s and 429s. Plain GETs only: nothing here uses cookies,
// and the contact endpoint stays same-origin. Retry-After is exposed so the site can say how long to wait.
const string SiteCorsPolicy = "Site";
var siteOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy(SiteCorsPolicy, policy => policy
        .WithOrigins(siteOrigins)
        .WithMethods("GET")
        .WithExposedHeaders("Retry-After"));
});
builder.Services.AddHttpClient<IChessComService, ChessComService>(client =>
{
    client.BaseAddress = new Uri("https://api.chess.com/pub/");
    // Chess.com asks API clients to send a descriptive User-Agent.
    client.DefaultRequestHeaders.UserAgent.ParseAdd("RankCmd.Server/1.0");
});
// Riot:ApiKey comes from user-secrets locally and the RIOT_API_KEY GitHub secret in production.
var riotApiKey = builder.Configuration["Riot:ApiKey"] ?? "";
builder.Services.AddHttpClient<IRiotPlayerService, RiotPlayerService>(client =>
{
    // account-v1 answers for every player from any regional route; americas is closest to the server.
    client.BaseAddress = new Uri("https://americas.api.riotgames.com/");
    client.DefaultRequestHeaders.Add("X-Riot-Token", riotApiKey);
});
builder.Services.AddHttpClient<ILeagueOfLegendsService, LeagueOfLegendsService>(client =>
{
    // No BaseAddress: league-v4 lives on the player's platform (na1, euw1, ...), so each call builds its own URL.
    client.DefaultRequestHeaders.Add("X-Riot-Token", riotApiKey);
});
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // Public contact form: allow each client IP 5 submissions per 10 minutes.
    options.AddPolicy(EmailService.ContactRateLimitPolicy, httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(10),
                QueueLimit = 0
            }));
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

// Must run first so everything after it sees the visitor's real IP and scheme.
app.UseForwardedHeaders();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Before the rate limiter, so its 429s carry CORS headers too.
app.UseCors(SiteCorsPolicy);

app.UseRateLimiter();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();