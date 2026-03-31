using GurukulPro.Application.Common;
using GurukulPro.Application.DTOs;
using GurukulPro.Application.Interfaces;
using GurukulPro.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace GurukulPro.Application.Services;

public class AuthService : IAuthService
{
    private readonly IRepository<Profile> _profileRepo;
    private readonly IRepository<School> _schoolRepo;
    private readonly IUnitOfWork _uow;
    private readonly IConfiguration _config;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IRepository<Profile> profileRepo,
        IRepository<School> schoolRepo,
        IUnitOfWork uow,
        IConfiguration config,
        ILogger<AuthService> logger)
    {
        _profileRepo = profileRepo;
        _schoolRepo = schoolRepo;
        _uow = uow;
        _config = config;
        _logger = logger;
    }

    public async Task<ServiceResult<LoginResponse>> LoginAsync(LoginRequest request)
    {
        try
        {
            var profiles = await _profileRepo.FindAsync(p => p.Email == request.Email);
            var profile = profiles.FirstOrDefault();

            if (profile is null || !BCrypt.Net.BCrypt.Verify(request.Password, profile.PasswordHash))
                return ServiceResult<LoginResponse>.Fail("Invalid email or password");

            var school = await _schoolRepo.GetByIdAsync(profile.SchoolId);
            var token = GenerateJwtToken(profile, school);
            var refreshToken = GenerateRefreshToken();

            return ServiceResult<LoginResponse>.Ok(new LoginResponse
            {
                Token = token,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(24),
                User = new UserDto
                {
                    Id = profile.Id,
                    FullName = profile.FullName,
                    Email = profile.Email,
                    Role = profile.Role,
                    SchoolId = profile.SchoolId,
                    SchoolName = school?.SchoolName ?? string.Empty
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for {Email}", request.Email);
            return ServiceResult<LoginResponse>.Fail("Login failed");
        }
    }

    public async Task<ServiceResult<LoginResponse>> RegisterSchoolAsync(RegisterSchoolRequest request)
    {
        try
        {
            var existing = await _profileRepo.FindAsync(p => p.Email == request.AdminEmail);
            if (existing.Any())
                return ServiceResult<LoginResponse>.Fail("Email already registered");

            var school = new School
            {
                SchoolName = request.SchoolName,
                AdminEmail = request.AdminEmail,
                Phone = request.Phone,
                Address = request.Address
            };
            await _schoolRepo.AddAsync(school);

            var profile = new Profile
            {
                SchoolId = school.Id,
                FullName = request.AdminName ?? request.SchoolName,
                Email = request.AdminEmail,
                Role = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };
            await _profileRepo.AddAsync(profile);
            await _uow.SaveChangesAsync();

            var token = GenerateJwtToken(profile, school);
            var refreshToken = GenerateRefreshToken();

            return ServiceResult<LoginResponse>.Ok(new LoginResponse
            {
                Token = token,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(24),
                User = new UserDto
                {
                    Id = profile.Id,
                    FullName = profile.FullName,
                    Email = profile.Email,
                    Role = profile.Role,
                    SchoolId = school.Id,
                    SchoolName = school.SchoolName
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registering school");
            return ServiceResult<LoginResponse>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<LoginResponse>> RefreshTokenAsync(string refreshToken)
    {
        // In production, store refresh tokens in DB and validate them
        // For simplicity, we return a failure here - client should re-login
        await Task.CompletedTask;
        return ServiceResult<LoginResponse>.Fail("Refresh token invalid or expired. Please login again.");
    }

    private string GenerateJwtToken(Profile profile, School? school)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            _config["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured")));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, profile.Id.ToString()),
            new Claim(ClaimTypes.Email, profile.Email),
            new Claim(ClaimTypes.Name, profile.FullName),
            new Claim(ClaimTypes.Role, profile.Role),
            new Claim("school_id", profile.SchoolId.ToString()),
            new Claim("school_name", school?.SchoolName ?? string.Empty)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(24),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string GenerateRefreshToken()
    {
        var randomNumber = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }
}
