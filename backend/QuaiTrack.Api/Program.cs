using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuaiTrack.Api.Data;
using QuaiTrack.Api.Hubs;
using QuaiTrack.Api.Repositories;
using QuaiTrack.Api.Services;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// ── Controllers ──────────────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "QuaiTrack API", Version = "v1" });
});

// ── Base de datos ─────────────────────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── SignalR ───────────────────────────────────────────────────────────────────
builder.Services.AddSignalR();

// ── CORS ──────────────────────────────────────────────────────────────────────
builder.Services.AddCors(options =>
{
   options.AddPolicy("RDLPolicy", policy =>
{
    policy
        .WithOrigins(
            "http://localhost:5173",
            "https://quaitrack.vercel.app"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// ── Rate Limiting ─────────────────────────────────────────────────────────────
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("login", config =>
    {
        config.PermitLimit          = 5;
        config.Window               = TimeSpan.FromMinutes(1);
        config.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        config.QueueLimit           = 0;
    });

    options.RejectionStatusCode = 429;

    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.StatusCode  = 429;
        context.HttpContext.Response.ContentType = "application/json";

        await context.HttpContext.Response.WriteAsync(
            """{"message": "Trop de tentatives. Veuillez réessayer dans 1 minute."}""",
            cancellationToken
        );
    };
});

// ── Repository pattern + Unit of Work ────────────────────────────────────────
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ── Servicios de negocio ──────────────────────────────────────────────────────
builder.Services.AddScoped<IDockService,      DockService>();
builder.Services.AddScoped<IPatioService,     PatioService>();
builder.Services.AddScoped<IGarageService,    GarageService>();
builder.Services.AddScoped<IReportService,    ReportService>();
builder.Services.AddScoped<IDieselService,    DieselService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();

// ── Auth ──────────────────────────────────────────────────────────────────────
builder.Services.AddScoped<AuthService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = builder.Configuration["Jwt:Issuer"],
            ValidAudience            = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey         = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                    context.Token = accessToken;
                return Task.CompletedTask;
            }
        };
    });

// ── Health checks ─────────────────────────────────────────────────────────────
builder.Services.AddHealthChecks();

var app = builder.Build();

// ── Middleware pipeline ───────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "QuaiTrack v1"));
}

app.UseCors("RDLPolicy");
app.UseRateLimiter(); 
// ── Security Headers ──────────────────────────────────────────────────────────
app.Use(async (context, next) =>
{
    context.Response.Headers.Append("X-Content-Type-Options",    "nosniff");
    context.Response.Headers.Append("X-Frame-Options",           "DENY");
    context.Response.Headers.Append("X-XSS-Protection",          "1; mode=block");
    context.Response.Headers.Append("Referrer-Policy",           "strict-origin-when-cross-origin");
    context.Response.Headers.Append("Permissions-Policy",        "camera=(), microphone=(), geolocation=()");
    context.Response.Headers.Append("Content-Security-Policy",   "default-src 'self'");
    await next();
});
// ── HSTS (solo producción) ────────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}
// app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

// ── Routes ────────────────────────────────────────────────────────────────────
app.MapControllers();
app.MapHub<QuaiHub>("/hubs/quai");
app.MapHealthChecks("/health");

// ── Auto-migrate en desarrollo ────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    var authService = scope.ServiceProvider.GetRequiredService<AuthService>();
    await authService.SeedPasswordsAsync();
}

app.Run();