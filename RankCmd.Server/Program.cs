using RankCmd.Server.ChessCom.Services;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.HttpOverrides;
using RankCmd.Server.Email.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// In production, requests arrive through a Cloudflare Tunnel, so the TCP peer is the
// cloudflared container, not the visitor. Cloudflare puts the visitor's real IP in
// CF-Connecting-IP; use it as RemoteIpAddress so per-IP rate limiting and logs work.
// Trusting any sender is safe only because port 8080 is bound to 127.0.0.1 (see
// compose.yaml): the tunnel is the only way in from outside this machine.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.ForwardedForHeaderName = "CF-Connecting-IP";
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddControllers();
builder.Services.AddHttpClient<IChessComService, ChessComService>(client =>
{
    client.BaseAddress = new Uri("https://api.chess.com/pub/");
    // Chess.com asks API clients to send a descriptive User-Agent.
    client.DefaultRequestHeaders.UserAgent.ParseAdd("RankCmd.Server/1.0");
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

app.UseRateLimiter();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();