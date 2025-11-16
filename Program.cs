using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using SaasMVP.Data;
using SaasMVP.Models;
using SaasMVP.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Add Database Context - Using PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
}

// Use only a DbContext factory (no scoped ApplicationDbContext) so we can safely
// create short-lived contexts in Blazor Server without concurrency issues.
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

// Add authentication services
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();

// Add custom services
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<IAssetService, AssetService>();
builder.Services.AddScoped<ICoinDataService, CoinDataService>();

var app = builder.Build();

// Ensure database is created and migrations are applied
using (var scope = app.Services.CreateScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();
    using var dbContext = factory.CreateDbContext();
    try
    {
        // Check if database exists, if not create it
        if (dbContext.Database.GetPendingMigrations().Any())
        {
            dbContext.Database.Migrate();
        }
        else if (!dbContext.Database.CanConnect())
        {
            dbContext.Database.EnsureCreated();
        }

        // Seed sample assets if none exist
        if (!dbContext.Assets.Any())
        {
            var sampleUser = dbContext.Users.FirstOrDefault();
            if (sampleUser != null)
            {
                var sampleAssets = new List<Asset>
                {
                    new Asset
                    {
                        UserId = sampleUser.Id,
                        Name = "S&P 500 Index",
                        Description = "Real-time S&P 500 market data and analysis",
                        ThumbnailUrl = "/images/sp500.png",
                        AssetData = "{\"type\":\"market_index\",\"symbol\":\"SPX\"}"
                    },
                    new Asset
                    {
                        UserId = sampleUser.Id,
                        Name = "Nasdaq 100",
                        Description = "Technology-focused Nasdaq 100 index tracking",
                        ThumbnailUrl = "/images/nasdaq.png",
                        AssetData = "{\"type\":\"market_index\",\"symbol\":\"NDX\"}"
                    },
                    new Asset
                    {
                        UserId = sampleUser.Id,
                        Name = "Dow Jones Industrial",
                        Description = "Dow Jones Industrial Average performance metrics",
                        ThumbnailUrl = "/images/dow.png",
                        AssetData = "{\"type\":\"market_index\",\"symbol\":\"DJI\"}"
                    }
                };

                dbContext.Assets.AddRange(sampleAssets);
                dbContext.SaveChanges();
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Database initialization error: {ex.Message}");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
