using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;
using VeloParts.Data;
using VeloParts.DTOs;
using VeloParts.Models;

namespace VeloParts.Services;

public class AuthService
{
    private const int Pbkdf2Iterations = 100_000;
    private const int SaltSizeBytes = 16;
    private const int HashSizeBytes = 32;

    private readonly AppDbContext _db;
    private readonly IConfiguration _configuration;

    public AuthService(AppDbContext db, IConfiguration configuration)
    {
        _db = db;
        _configuration = configuration;
    }

    public async Task<int> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken)
    {
        var username = request.Username.Trim();
        var email = request.Email.Trim();

        var usernameNormalized = username.ToLowerInvariant();
        var emailNormalized = email.ToLowerInvariant();

        var existingUser = await _db.Users
            .AnyAsync(u =>
                u.Username.ToLower() == usernameNormalized ||
                u.Email.ToLower() == emailNormalized,
                cancellationToken);

        if (existingUser)
            throw new InvalidOperationException("Username or email already exists.");

        var roleName = string.IsNullOrWhiteSpace(request.RoleName) ? "User" : request.RoleName.Trim();
        var roleNameNormalized = roleName.ToLowerInvariant();

        var role = await _db.Roles
            .FirstOrDefaultAsync(r => r.RoleName.ToLower() == roleNameNormalized, cancellationToken);

        if (role is null)
        {
            role = new Role
            {
                RoleName = roleName,
                Description = null,
                CreatedAt = DateTime.UtcNow
            };

            _db.Roles.Add(role);
        }

        var user = new User
        {
            Username = username,
            Email = email,
            PasswordHash = HashPassword(request.Password),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        user.UserRoles.Add(new UserRole
        {
            Role = role,
            AssignedAt = DateTime.UtcNow
        });

        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);

        return user.UserId;
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken)
    {
        var identifier = request.UsernameOrEmail.Trim();
        var identifierNormalized = identifier.ToLowerInvariant();

        // Fetch user + roles so we can add role claims.
        var user = await _db.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(
                u => u.Username.ToLower() == identifierNormalized || u.Email.ToLower() == identifierNormalized,
                cancellationToken);

        if (user is null || !user.IsActive)
            return null;

        if (!VerifyPassword(request.Password, user.PasswordHash))
            return null;

        var roles = user.UserRoles.Select(ur => ur.Role.RoleName).ToList();

        var token = CreateJwtToken(user.UserId, user.Username, roles);

        return new AuthResponseDto
        {
            Token = token.Token,
            ExpiresAt = token.ExpiresAt,
            Username = user.Username,
            Roles = roles
        };
    }

    private (string Token, DateTime ExpiresAt) CreateJwtToken(int userId, string username, List<string> roles)
    {
        var jwtKey = _configuration["Jwt:Key"];
        var jwtIssuer = _configuration["Jwt:Issuer"];
        var jwtAudience = _configuration["Jwt:Audience"];
        var jwtExpiresMinutes = _configuration.GetValue<int?>("Jwt:ExpiresMinutes") ?? 60;

        if (string.IsNullOrWhiteSpace(jwtKey))
            throw new InvalidOperationException("JWT key is missing in configuration.");
        if (string.IsNullOrWhiteSpace(jwtIssuer))
            throw new InvalidOperationException("JWT issuer is missing in configuration.");
        if (string.IsNullOrWhiteSpace(jwtAudience))
            throw new InvalidOperationException("JWT audience is missing in configuration.");

        var expiresAt = DateTime.UtcNow.AddMinutes(jwtExpiresMinutes);
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(ClaimTypes.Name, username),
            new(ClaimTypes.NameIdentifier, userId.ToString())
        };

        foreach (var role in roles.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        var tokenHandler = new JwtSecurityTokenHandler();
        return (tokenHandler.WriteToken(token), expiresAt);
    }

    private static string HashPassword(string password)
    {
        // PBKDF2: salt + iterations + hash -> store as iterations.salt.hash
        using var rng = RandomNumberGenerator.Create();
        var salt = new byte[SaltSizeBytes];
        rng.GetBytes(salt);

        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Pbkdf2Iterations, HashAlgorithmName.SHA256);
        var hash = pbkdf2.GetBytes(HashSizeBytes);

        return $"{Pbkdf2Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    private static bool VerifyPassword(string password, string storedPasswordHash)
    {
        // Expected format: iterations.salt.hash
        var parts = storedPasswordHash.Split('.');
        if (parts.Length != 3)
            return false;

        if (!int.TryParse(parts[0], out var iterations))
            return false;

        var salt = Convert.FromBase64String(parts[1]);
        var storedHash = Convert.FromBase64String(parts[2]);

        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
        var computedHash = pbkdf2.GetBytes(storedHash.Length);

        return CryptographicOperations.FixedTimeEquals(storedHash, computedHash);
    }
}

