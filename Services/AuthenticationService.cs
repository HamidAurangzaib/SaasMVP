using Microsoft.EntityFrameworkCore;
using SaasMVP.Data;
using SaasMVP.Models;
using SaasMVP.Models.DTOs;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SaasMVP.Services;

public interface IAuthenticationService
{
    Task<(bool Success, string Message, User? User)> RegisterAsync(RegistrationDto dto);
    Task<(bool Success, string Message, string? Token)> LoginAsync(LoginDto dto);
    Task<bool> LogoutAsync(string token);
    Task<User?> GetUserByTokenAsync(string token);
    Task<(bool Success, string Message)> RequestPasswordResetAsync(string email);
    Task<(bool Success, string Message)> ResetPasswordAsync(PasswordResetDto dto);
    Task<(bool Success, string Message)> UpdateProfileAsync(int userId, UpdateProfileDto dto);
    Task<User?> GetUserByIdAsync(int userId);
}

public class AuthenticationService : IAuthenticationService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
    private const int SessionExpirationDays = 30;
    private const int ResetTokenExpirationHours = 24;

    public AuthenticationService(IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<(bool Success, string Message, User? User)> RegisterAsync(RegistrationDto dto)
    {
        await using var context = _contextFactory.CreateDbContext();

        // Check if email already exists
        var existingUser = await context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (existingUser != null)
        {
            return (false, "Email already registered", null);
        }

        // Create billing info JSON
        var billingInfo = new
        {
            Address = dto.BillingAddress,
            PaymentMethod = dto.PaymentMethod
        };

        var user = new User
        {
            Email = dto.Email,
            Name = dto.Name,
            Organization = dto.Organization,
            PlanName = dto.PlanName,
            PasswordHash = HashPassword(dto.Password),
            BillingInfo = JsonSerializer.Serialize(billingInfo),
            EmailConfirmed = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        // Seed starter assets so new accounts see curated dashboards immediately
        var starterAssets = new List<Asset>
        {
            new()
            {
                UserId = user.Id,
                Name = "S&P 500 Index",
                Description = "Large-cap US equities benchmark with 500 top companies.",
                ThumbnailUrl = "/images/asset-sp500.svg",
                AssetData = "{\"type\":\"market_index\",\"symbol\":\"SPX\"}",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new()
            {
                UserId = user.Id,
                Name = "Nasdaq 100",
                Description = "Technology-heavy Nasdaq composite of 100 leading firms.",
                ThumbnailUrl = "/images/asset-nasdaq.svg",
                AssetData = "{\"type\":\"market_index\",\"symbol\":\"NDX\"}",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new()
            {
                UserId = user.Id,
                Name = "Dow Jones Industrial",
                Description = "Thirty blue-chip US companies representing industrial strength.",
                ThumbnailUrl = "/images/asset-dow.svg",
                AssetData = "{\"type\":\"market_index\",\"symbol\":\"DJI\"}",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        context.Assets.AddRange(starterAssets);
        await context.SaveChangesAsync();

        return (true, "Registration successful", user);
    }

    public async Task<(bool Success, string Message, string? Token)> LoginAsync(LoginDto dto)
    {
        await using var context = _contextFactory.CreateDbContext();

        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (user == null || !VerifyPassword(dto.Password, user.PasswordHash))
        {
            return (false, "Invalid email or password", null);
        }

        // Create session
        var token = GenerateSecureToken();
        var expirationDays = dto.RememberMe ? SessionExpirationDays : 1;
        
        var session = new Session
        {
            UserId = user.Id,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddDays(expirationDays),
            CreatedAt = DateTime.UtcNow
        };

        context.Sessions.Add(session);
        await context.SaveChangesAsync();

        return (true, "Login successful", token);
    }

    public async Task<bool> LogoutAsync(string token)
    {
        await using var context = _contextFactory.CreateDbContext();

        var session = await context.Sessions.FirstOrDefaultAsync(s => s.Token == token);
        if (session != null)
        {
            context.Sessions.Remove(session);
            await context.SaveChangesAsync();
            return true;
        }
        return false;
    }

    public async Task<User?> GetUserByTokenAsync(string token)
    {
        await using var context = _contextFactory.CreateDbContext();

        var session = await context.Sessions
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Token == token && s.ExpiresAt > DateTime.UtcNow);

        return session?.User;
    }

    public async Task<(bool Success, string Message)> RequestPasswordResetAsync(string email)
    {
        await using var context = _contextFactory.CreateDbContext();

        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null)
        {
            // Don't reveal if email exists
            return (true, "If the email exists, a reset link has been sent");
        }

        // Remove old tokens
        var oldTokens = await context.PasswordResetTokens
            .Where(t => t.UserId == user.Id)
            .ToListAsync();
        context.PasswordResetTokens.RemoveRange(oldTokens);

        // Create new token
        var token = GenerateSecureToken();
        var resetToken = new PasswordResetToken
        {
            Token = token,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddHours(ResetTokenExpirationHours),
            CreatedAt = DateTime.UtcNow
        };

        context.PasswordResetTokens.Add(resetToken);
        await context.SaveChangesAsync();

        // In production, send email here
        Console.WriteLine($"Password reset token for {email}: {token}");
        Console.WriteLine($"Reset link: /reset-password?token={token}");

        return (true, "If the email exists, a reset link has been sent");
    }

    public async Task<(bool Success, string Message)> ResetPasswordAsync(PasswordResetDto dto)
    {
        await using var context = _contextFactory.CreateDbContext();

        var resetToken = await context.PasswordResetTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Token == dto.Token && t.ExpiresAt > DateTime.UtcNow);

        if (resetToken == null)
        {
            return (false, "Invalid or expired reset token");
        }

        // Update password
        resetToken.User.PasswordHash = HashPassword(dto.NewPassword);
        resetToken.User.UpdatedAt = DateTime.UtcNow;

        // Remove used token
        context.PasswordResetTokens.Remove(resetToken);
        
        // Invalidate all sessions
        var sessions = await context.Sessions.Where(s => s.UserId == resetToken.UserId).ToListAsync();
        context.Sessions.RemoveRange(sessions);

        await context.SaveChangesAsync();

        return (true, "Password reset successful");
    }

    public async Task<(bool Success, string Message)> UpdateProfileAsync(int userId, UpdateProfileDto dto)
    {
        await using var context = _contextFactory.CreateDbContext();

        var user = await context.Users.FindAsync(userId);
        if (user == null)
        {
            return (false, "User not found");
        }

        // Check if email is being changed and if it's already taken
        if (user.Email != dto.Email)
        {
            var existingUser = await context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (existingUser != null)
            {
                return (false, "Email already in use");
            }
        }

        user.Name = dto.Name;
        user.Email = dto.Email;
        user.Organization = dto.Organization;
        user.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        return (true, "Profile updated successfully");
    }

    public async Task<User?> GetUserByIdAsync(int userId)
    {
        await using var context = _contextFactory.CreateDbContext();
        return await context.Users.FindAsync(userId);
    }

    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + "SaltKey123")); // In production, use proper salt
        return Convert.ToBase64String(hashedBytes);
    }

    private bool VerifyPassword(string password, string hash)
    {
        return HashPassword(password) == hash;
    }

    private string GenerateSecureToken()
    {
        var randomBytes = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }
}

