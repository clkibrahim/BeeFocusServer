using BeeFocus.Users;
using BeeFocus.Users.Endpoints;
using BeeFocus.Auth;
using BeeFocus.Auth.Endpoints;
using BeeFocus.Subjects.Extensions;
using BeeFocus.Subjects.Endpoints;
using BeeFocus.StudySessions.Extensions;
using BeeFocus.Analytics.Extensions;
using BeeFocus.Analytics.Endpoints;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

// Mobil cihazlardan erişim için tüm IP'leri dinle
builder.WebHost.UseUrls("http://0.0.0.0:5000");

var connectionString = builder.Configuration.GetConnectionString("Postgres");

// Add modules
builder.Services.AddUsersModule(connectionString!);
builder.Services.AddAuthModule(connectionString!);
builder.Services.AddSubjectsModule(connectionString!);
builder.Services.AddStudySessionsModule(connectionString!);
builder.Services.AddAnalyticsModule();
builder.Services.AddMediatR(cfg => 
{
    cfg.RegisterServicesFromAssemblyContaining<BeeFocus.Auth.Application.Commands.Login.LoginCommand>();
    cfg.RegisterServicesFromAssemblyContaining<BeeFocus.Subjects.Application.Queries.GetAllSubjects.GetAllSubjectsQuery>();
    cfg.RegisterServicesFromAssemblyContaining<BeeFocus.StudySessions.Application.Commands.StartSession.StartSessionCommand>();
    cfg.RegisterServicesFromAssemblyContaining<BeeFocus.Analytics.Application.Queries.GetAllTimeStats.GetAllTimeStatsQuery>();
});

// JWT Authentication - IMPORTANT: Clear default claim mappings first
System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

// Enable PII logging for debugging
Microsoft.IdentityModel.Logging.IdentityModelEventSource.ShowPII = true;

var jwtSecret = builder.Configuration["Jwt:Secret"]!;
var jwtIssuer = builder.Configuration["Jwt:Issuer"]!;
var jwtAudience = builder.Configuration["Jwt:Audience"]!;

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
        NameClaimType = "sub"  // Map "sub" claim as the name identifier
    };
    
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var token = context.Request.Headers["Authorization"].ToString();
            Console.WriteLine($"Received Authorization header: '{token}'");
            return Task.CompletedTask;
        },
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine($"Authentication failed: {context.Exception.Message}");
            Console.WriteLine($"Exception type: {context.Exception.GetType().Name}");
            if (context.Exception.InnerException != null)
            {
                Console.WriteLine($"Inner exception: {context.Exception.InnerException.Message}");
            }
            return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
            Console.WriteLine("Token validated successfully");
            var claims = context.Principal?.Claims.Select(c => $"{c.Type}: {c.Value}");
            Console.WriteLine($"Claims: {string.Join(", ", claims ?? Array.Empty<string>())}");
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();

// HttpContextAccessor
builder.Services.AddHttpContextAccessor();

// CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. Just enter your token (without 'Bearer' prefix)"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Global Exception Handler
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";

        var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
        var exception = exceptionHandlerPathFeature?.Error;

        if (exception is ValidationException validationException)
        {
            context.Response.StatusCode = 400;
            var errors = validationException.Errors.Select(e => new
            {
                Property = e.PropertyName,
                Error = e.ErrorMessage
            });

            await context.Response.WriteAsJsonAsync(new
            {
                Message = "Validation failed",
                Errors = errors
            });
        }
        else
        {
            await context.Response.WriteAsJsonAsync(new
            {
                Message = exception?.Message ?? "An error occurred"
            });
        }
    });
});

// app.UseHttpsRedirection(); // Mobil erişim için devre dışı bırakıldı
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

// Map endpoints
app.MapAuthEndpoints();
app.MapUserEndpoints();
app.MapSubjectsEndpoints();
app.MapStudySessionsEndpoints();
app.MapAnalyticsEndpoints();


app.Run();
