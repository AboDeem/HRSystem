using System.Globalization;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using SMIT.HR.API.Exceptions;
using SMIT.HR.API.RateLimiting;
using SMIT.HR.Application;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Infrastructure;
using SMIT.HR.Infrastructure.Authentication;

var builder = WebApplication.CreateBuilder(args);

// Optional untracked overrides for local development secrets (gitignored). Never present in real deployments.
// إعدادات محلية اختيارية وغير متتبعة بـ git لأسرار التطوير. لا تُستخدم في أي بيئة نشر فعلية.
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

// Avoids Windows Event Log writes in restricted local/dev hosts.
// يتجنب الكتابة في Windows Event Log في بيئات التطوير ذات الصلاحيات المحدودة.
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
                 ?? throw new InvalidOperationException("JWT options are not configured.");

// Fails fast instead of silently signing tokens with a missing or weak key.
// يوقف التشغيل بدلاً من توقيع الرموز بمفتاح غير موجود أو ضعيف.
if (string.IsNullOrWhiteSpace(jwtOptions.SigningKey) || jwtOptions.SigningKey.Length < 32)
{
    throw new InvalidOperationException(
        "Jwt:SigningKey is missing or shorter than 32 characters. Set it via appsettings.Local.json " +
        "(copy appsettings.Local.json.example) or the Jwt__SigningKey environment variable.");
}

// Registers application use cases and infrastructure adapters.
// يسجل حالات استخدام التطبيق ومحولات البنية التحتية.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Prepares localization, ProblemDetails errors, and Swagger metadata.
// يجهز دعم اللغة وأخطاء ProblemDetails وبيانات Swagger.
builder.Services.AddLocalization();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.CustomSchemaIds(type => type.FullName?.Replace("+", ".") ?? type.Name);
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Validates JWT tokens and maps claims to ASP.NET authorization.
// يتحقق من JWT ويربط المطالبات بنظام الصلاحيات في ASP.NET.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role,
            ClockSkew = TimeSpan.FromMinutes(2)
        };
    });

// Defines role-based access rules shared by controllers.
// يحدد قواعد الوصول حسب الدور والمستخدمة في Controllers.
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(
        AuthorizationPolicies.AnyAuthenticatedUser,
        policy => policy.RequireAuthenticatedUser());

    options.AddPolicy(
        AuthorizationPolicies.AdminOnly,
        policy => policy.RequireRole(ApplicationRoles.Admin));

    options.AddPolicy(
        AuthorizationPolicies.HrOrAdmin,
        policy => policy.RequireRole(ApplicationRoles.Admin, ApplicationRoles.Hr));
});

// Throttles login attempts per client IP to slow down credential-guessing.
// يحد من محاولات تسجيل الدخول لكل عنوان IP لإبطاء تخمين بيانات الاعتماد.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy(RateLimiterPolicies.Login, httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                Window = TimeSpan.FromMinutes(1),
                PermitLimit = 10,
                QueueLimit = 0
            }));
});

var app = builder.Build();

var supportedCultures = new[]
{
    new CultureInfo("en-SA"),
    new CultureInfo("ar-SA")
};

// Keeps the API ready for bilingual UX before the React app is added.
// يبقي الـ API جاهزا لتجربة ثنائية اللغة قبل إضافة واجهة React.
app.UseExceptionHandler();
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en-SA"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Orders middleware so HTTPS, authentication, authorization, and routing run consistently.
// يرتب Middleware لضمان تشغيل HTTPS والمصادقة والصلاحيات والتوجيه بشكل ثابت.
app.UseHttpsRedirection();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/", () => "SMIT HR API is running");

if (app.Environment.IsDevelopment())
{
    // Applies migrations and seed data after SQL Server becomes reachable.
    // يطبق migrations وبيانات seed بعد أن تصبح قاعدة SQL Server جاهزة.
    await InitializeInfrastructureWithRetryAsync(app.Services);
}

app.Run();

static async Task InitializeInfrastructureWithRetryAsync(IServiceProvider serviceProvider)
{
    const int maxAttempts = 12;
    var delay = TimeSpan.FromSeconds(5);

    for (var attempt = 1; attempt <= maxAttempts; attempt++)
    {
        try
        {
            await serviceProvider.InitializeInfrastructureAsync();
            return;
        }
        catch when (attempt < maxAttempts)
        {
            await Task.Delay(delay);
        }
    }

    await serviceProvider.InitializeInfrastructureAsync();
}

public partial class Program;
