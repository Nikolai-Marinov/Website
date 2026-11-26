
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data; // Replace MyApi with your project's namespace
using WebApplication1.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDataProtection()
    .PersistKeysToDbContext<ApplicationDbContext>();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddHttpClient(nameof(CloudinaryMediaStorage));
builder.Services.AddScoped<CloudinaryMediaStorage>();
builder.Services.AddHttpClient<IAppEmailSender, AppsScriptEmailSender>();
builder.Services.AddScoped<AccountEmailConfirmationService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "Opaque access token",
        In = Microsoft.OpenApi.ParameterLocation.Header,
        Description = "Enter your Identity access token."
    });

    options.AddSecurityRequirement(document =>
        new Microsoft.OpenApi.OpenApiSecurityRequirement
        {
            [new Microsoft.OpenApi.OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

// PostgreSQL database connection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        BuildDatabaseConnectionString(builder.Configuration)));

builder.Services
    .AddIdentityApiEndpoints<IdentityUser>(options =>
    {
        options.SignIn.RequireConfirmedEmail = true;
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactFrontend", policy =>
    {
        var configuredOrigins = builder.Configuration["FRONTEND_ORIGINS"];
        var origins = string.IsNullOrWhiteSpace(configuredOrigins)
            ? new[] { "http://localhost:5173" }
            : configuredOrigins.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        policy
            .WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();
// Create the application roles if they don't already exist.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();

    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles =
    {
        "Parent",
        "Admin",
        "HealthcareProfessional"
    };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    // Optional first-admin bootstrap. Set ADMIN_EMAIL and ADMIN_PASSWORD in the
    // API environment once; the account is created/promoted during startup.
    var adminEmail = builder.Configuration["ADMIN_EMAIL"]?.Trim();
    var adminPassword = builder.Configuration["ADMIN_PASSWORD"];
    if (!string.IsNullOrWhiteSpace(adminEmail))
    {
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var bootstrapAdmin = await userManager.FindByEmailAsync(adminEmail);
        if (bootstrapAdmin is null)
        {
            if (string.IsNullOrWhiteSpace(adminPassword))
                throw new InvalidOperationException("ADMIN_PASSWORD is required when ADMIN_EMAIL does not belong to an existing user.");
            bootstrapAdmin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
            var createResult = await userManager.CreateAsync(bootstrapAdmin, adminPassword);
            if (!createResult.Succeeded)
                throw new InvalidOperationException("The bootstrap administrator could not be created: " + string.Join("; ", createResult.Errors.Select(error => error.Description)));
        }

        if (!await userManager.IsInRoleAsync(bootstrapAdmin, "Admin"))
        {
            var roleResult = await userManager.AddToRoleAsync(bootstrapAdmin, "Admin");
            if (!roleResult.Succeeded)
                throw new InvalidOperationException("The bootstrap administrator role could not be assigned.");
        }
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.UseCors("ReactFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGroup("/auth").MapIdentityApi<IdentityUser>();
app.Run();

static string? BuildDatabaseConnectionString(IConfiguration configuration)
{
    var databaseUrl = configuration["DATABASE_URL"];
    if (string.IsNullOrWhiteSpace(databaseUrl))
        return configuration.GetConnectionString("DefaultConnection");

    if (!Uri.TryCreate(databaseUrl, UriKind.Absolute, out var uri) ||
        (uri.Scheme != "postgres" && uri.Scheme != "postgresql"))
        throw new InvalidOperationException("DATABASE_URL must be a valid PostgreSQL URL.");

    var builder = new Npgsql.NpgsqlConnectionStringBuilder
    {
        Host = uri.Host,
        Port = uri.IsDefaultPort ? 5432 : uri.Port,
        Username = Uri.UnescapeDataString(uri.UserInfo.Split(':', 2)[0]),
        Password = Uri.UnescapeDataString(uri.UserInfo.Split(':', 2).ElementAtOrDefault(1) ?? string.Empty),
        Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
        SslMode = Npgsql.SslMode.Require
    };

    return builder.ConnectionString;
}
