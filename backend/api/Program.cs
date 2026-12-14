using System.Text;
using System.Text.Json;
using System.Threading.RateLimiting;
using System.Net;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using PeluAR.Api.Contracts;
using PeluAR.Api.Infrastructure;
using PeluAR.Application.Appointments;
using PeluAR.Application.Auth;
using PeluAR.Application.Availability;
using PeluAR.Application.Branches;
using PeluAR.Application.Clients;
using PeluAR.Application.Common;
using PeluAR.Application.Notifications;
using PeluAR.Application.Professionals;
using PeluAR.Application.PublicCatalog;
using PeluAR.Application.Schedules;
using PeluAR.Application.Services;
using PeluAR.Application.TimeOffs;
using PeluAR.Data;
using PeluAR.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default") ?? "Data Source=peluar.db";
var trustedProxies = builder.Configuration.GetSection("ReverseProxy:KnownProxies").Get<string[]>() ?? [];
if (trustedProxies.Length > 0)
{
    builder.Services.Configure<ForwardedHeadersOptions>(options =>
    {
        options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        options.ForwardLimit = 1;
        options.KnownProxies.Clear();
        options.KnownIPNetworks.Clear();
        foreach (var proxy in trustedProxies)
            options.KnownProxies.Add(IPAddress.Parse(proxy));
    });
}
var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()
    ?? throw new InvalidOperationException("Jwt configuration is missing.");
jwtOptions.Validate();

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
    options.Filters.Add(new AuthorizeFilter());
});
builder.Services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(x => x.Value?.Errors.Count > 0)
            .ToDictionary(
                x => JsonNamingPolicy.CamelCase.ConvertName(x.Key),
                x => x.Value!.Errors.Select(_ => "Valor inválido.").Distinct().ToArray());

        var problem = new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Solicitud inválida",
            Detail = "Revisá los datos ingresados.",
            Instance = context.HttpContext.Request.Path
        };
        problem.Extensions["code"] = ErrorCodes.ValidationError;

        return new ObjectResult(problem)
        {
            StatusCode = StatusCodes.Status400BadRequest,
            ContentTypes = { "application/problem+json" }
        };
    };
});
builder.Services.AddHttpLogging(options =>
{
    options.LoggingFields = HttpLoggingFields.RequestMethod | HttpLoggingFields.RequestPath | HttpLoggingFields.ResponseStatusCode | HttpLoggingFields.Duration;
});
builder.Services.AddCors(options =>
{
    var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? ["http://localhost:5173"];
    options.AddPolicy("Frontend", policy => policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod());
});
builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("login", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
    options.AddPolicy("booking", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 30,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, cancellationToken) =>
    {
        var response = context.HttpContext.Response;
        if (response.HasStarted) return;

        var retryAfter = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var metadata)
            ? (int)metadata.TotalSeconds
            : 60;
        response.Headers.RetryAfter = retryAfter.ToString();
        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status429TooManyRequests,
            Title = "Demasiadas solicitudes",
            Detail = "Intentá de nuevo más tarde.",
            Instance = context.HttpContext.Request.Path
        };
        problem.Extensions["code"] = ErrorCodes.RateLimitExceeded;

        await response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", cancellationToken: cancellationToken);
    };
});
builder.Services.AddData(connectionString);
builder.Services.AddSingleton(jwtOptions);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IBranchService, BranchService>();
builder.Services.AddScoped<IServiceCatalogService, ServiceCatalogService>();
builder.Services.AddScoped<IProfessionalCatalogService, ProfessionalCatalogService>();
builder.Services.AddScoped<IScheduleService, ScheduleService>();
builder.Services.AddScoped<ITimeOffService, TimeOffService>();
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<IHolidayProvider, ArgentinaHolidayProvider>(client => { client.BaseAddress = new Uri("https://api.argentinadatos.com/"); client.Timeout = TimeSpan.FromSeconds(5); });
builder.Services.AddScoped<IAvailabilityService, AvailabilityService>();
builder.Services.AddScoped<IAppointmentBookingService, AppointmentBookingService>();
builder.Services.AddScoped<IAppointmentQueryService, AppointmentQueryService>();
builder.Services.AddScoped<IAppointmentLifecycleService, AppointmentLifecycleService>();
builder.Services.AddScoped<INoShowService, NoShowService>();
builder.Services.AddSingleton(new WhatsAppOptions { Enabled = builder.Configuration.GetValue<bool>("WhatsApp:Enabled") });
builder.Services.AddSingleton<IWhatsAppSender, LoggingWhatsAppSender>();
builder.Services.AddScoped<IWhatsAppReminderService, WhatsAppReminderService>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IPublicCatalogService, PublicCatalogService>();
builder.Services.AddSingleton<IPasswordHasher<AdminUser>, PasswordHasher<AdminUser>>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentTenant, HttpCurrentTenant>();
builder.Services.AddHostedService<AdminSeeder>();
builder.Services.AddHostedService<NoShowBackgroundService>();
builder.Services.AddHostedService<WhatsAppReminderBackgroundService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                if (context.Response.HasStarted) return;

                var problem = new ProblemDetails
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "No autorizado",
                    Detail = "Tenés que iniciar sesión.",
                    Instance = context.Request.Path
                };
                problem.Extensions["code"] = ErrorCodes.Unauthorized;

                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", cancellationToken: context.HttpContext.RequestAborted);
            },
            OnForbidden = async context =>
            {
                if (context.Response.HasStarted) return;

                var problem = new ProblemDetails
                {
                    Status = StatusCodes.Status403Forbidden,
                    Title = "Prohibido",
                    Detail = "No tenés permisos para realizar esta operación.",
                    Instance = context.Request.Path
                };
                problem.Extensions["code"] = ErrorCodes.Forbidden;

                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", cancellationToken: context.HttpContext.RequestAborted);
            }
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Token JWT del administrador."
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
    options.OperationFilter<AnonymousOperationFilter>();
});

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<PeluARDbContext>();
    await dbContext.Database.MigrateAsync();
}

if (trustedProxies.Length > 0)
    app.UseForwardedHeaders();

app.UseHttpLogging();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseStatusCodePages(async statusCodeContext =>
{
    var response = statusCodeContext.HttpContext.Response;
    if (response.HasStarted) return;

    var status = response.StatusCode;
    var (code, title, detail) = status switch
    {
        StatusCodes.Status404NotFound => (ErrorCodes.NotFound, "No encontrado", "El recurso solicitado no existe."),
        StatusCodes.Status405MethodNotAllowed => (ErrorCodes.InvalidRequest, "Método no permitido", "El método HTTP no está permitido para este recurso."),
        _ => (ErrorCodes.InvalidRequest, "Solicitud inválida", "La solicitud no se pudo procesar.")
    };

    var problem = new ProblemDetails
    {
        Status = status,
        Title = title,
        Detail = detail,
        Instance = statusCodeContext.HttpContext.Request.Path
    };
    problem.Extensions["code"] = code;

    await response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", cancellationToken: statusCodeContext.HttpContext.RequestAborted);
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseCors("Frontend");

app.UseRateLimiter();

app.UseAuthentication();

app.UseAuthorization();

app.MapGet("/health/live", () => Results.Ok()).AllowAnonymous();
app.MapGet("/health/ready", async (PeluARDbContext dbContext, ILogger<Program> logger, CancellationToken cancellationToken) =>
{
    try
    {
        await dbContext.AdminUsers.AnyAsync(cancellationToken);
        return Results.Ok();
    }
    catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
    {
        logger.LogError(exception, "Database readiness check failed.");
        return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    }
}).AllowAnonymous();
app.MapControllers();

app.Run();

public partial class Program
{
}
