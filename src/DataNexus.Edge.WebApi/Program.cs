using DataNexus.Application;
using DataNexus.Application.Auth;
using DataNexus.Domain.Entities;
using DataNexus.Infrastructure;
using DataNexus.Infrastructure.Persistence;
using DataNexus.Shared;
using DataNexus.Shared.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Bind options
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));


builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddHealthChecks().AddSqlServer(builder.Configuration.GetConnectionString("SqlServer")!);

// Đối xứng (HMAC SHA-256)
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()!;
var keyBytes = Encoding.UTF8.GetBytes(jwt.Key);
var signingKey = new SymmetricSecurityKey(keyBytes);

// 1) AuthN + AuthZ
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        // Đặt trực tiếp TokenValidationParameters (KHÔNG dùng ActorValidationParameters)
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = signingKey
        };
    });

builder.Services.AddAuthorization();           // <-- BẮT BUỘC
builder.Services.AddControllers();             // <-- Cần nếu dùng MapControllers()

// 2) Bind options
builder.Services.Configure<PipelineOptions>(builder.Configuration.GetSection("Pipeline"));
builder.Services.Configure<StorageOptions>(builder.Configuration.GetSection("Storage"));

// 3) DI hạ tầng
builder.Services.AddInfrastructure(builder.Configuration);

// PasswordHasher (PBKDF2)
builder.Services.AddSingleton<IPasswordHasher<UserAccount>, PasswordHasher<UserAccount>>();

// AuthService
builder.Services.AddScoped<IAuthService, AuthService>();

// ===== 4) Swagger + nút Authorize (Bearer) =====
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "DataNexus API", Version = "v1" });

    var jwtScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Nhập token theo dạng: Bearer {token}"
    };

    // Đăng ký scheme tên "Bearer" để UI hiện nút Authorize
    c.AddSecurityDefinition("Bearer", jwtScheme);

    // Yêu cầu mặc định: mọi endpoint dùng scheme này (trừ khi bạn override)
    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header,
            },
            Array.Empty<string>()  // <-- đối số thứ 2: danh sách scopes
        }
    });
});

var app = builder.Build();

// Apply migrations automatically (dev/UAT; cân nhắc tắt ở prod nếu bạn muốn kiểm soát CI/CD)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DataNexusDbContext>();
    await db.Database.MigrateAsync();
}

app.MapHealthChecks("/health/db");

// 5) Middleware thứ tự đúng
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();  // AuthN trước
app.UseAuthorization();   // rồi AuthZ

// 6) Routes
app.MapGet("/health", () => Results.Ok(new { status = "ok", time = DateTimeOffset.Now }));
app.MapControllers();     // Controller endpoints

app.Run();
