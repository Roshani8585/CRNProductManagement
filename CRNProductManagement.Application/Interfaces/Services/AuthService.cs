using CRNProductManagement.Application.Common.Constants;
using CRNProductManagement.Application.DTOs.Auth;
using CRNProductManagement.Application.Interfaces.Repositories;
using CRNProductManagement.Application.Interfaces.Services;
using CRNProductManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;




namespace CRNProductManagement.Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    public AuthService(
     UserManager<ApplicationUser> userManager,
     RoleManager<IdentityRole> roleManager,
     IConfiguration configuration,
     IRefreshTokenRepository refreshTokenRepository)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
        _refreshTokenRepository = refreshTokenRepository;
    }
    public async Task<string> RegisterAsync(RegisterRequest request)
    {
        var userExists = await _userManager.FindByEmailAsync(request.Email);

        if (userExists != null)
        {
            throw new Exception("User already exists.");
        }

        var user = new ApplicationUser
        {
            FullName = request.FullName,
            Email = request.Email,
            UserName = request.Email
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            throw new Exception(
                string.Join(",", result.Errors.Select(x => x.Description)));
        }

        // Create User Role if not exists
        if (!await _roleManager.RoleExistsAsync(RoleConstants.User))
        {
            await _roleManager.CreateAsync(
                new IdentityRole(RoleConstants.User));
        }

        // Assign User role
        await _userManager.AddToRoleAsync(
            user,
            RoleConstants.User);

        return "User Registered Successfully";
    }
    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null ||
            !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        var token = await GenerateJwtToken(user);
        var refreshToken = GenerateRefreshToken();

        var refreshTokenEntity = new RefreshToken
        {
            Token = refreshToken,
            UserId = user.Id,
            ExpiryDate = DateTime.UtcNow.AddDays(7),
            IsRevoked = false
        };

        await _refreshTokenRepository.AddAsync(refreshTokenEntity);

        await _refreshTokenRepository.SaveChangesAsync();

        return new AuthResponse
        {
            AccessToken = token,
            RefreshToken = refreshToken,
            Expiration = DateTime.UtcNow.AddMinutes(15)
        };

    }
    public async Task<AuthResponse> RefreshTokenAsync(
    RefreshTokenRequest request)
    {
        var storedToken =
            await _refreshTokenRepository
                .GetByTokenAsync(request.RefreshToken);

        if (storedToken == null ||
            storedToken.IsRevoked ||
            storedToken.ExpiryDate < DateTime.UtcNow)
        {
            throw new UnauthorizedAccessException(
                "Invalid Refresh Token");
        }

        var accessToken =
            await GenerateJwtToken(storedToken.User);

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = storedToken.Token,
            Expiration = DateTime.UtcNow.AddMinutes(15)
        };
    }
    public async Task LogoutAsync(string refreshToken)
    {
        var token =
            await _refreshTokenRepository
                .GetByTokenAsync(refreshToken);

        if (token != null)
        {
            token.IsRevoked = true;

            await _refreshTokenRepository.SaveChangesAsync();
        }
    }
    private async Task<string> GenerateJwtToken(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);

        var claims = new List<Claim>
    {
        new Claim(JwtRegisteredClaimNames.Sub, user.Id),
        new Claim(JwtRegisteredClaimNames.Email, user.Email!),
        new Claim(JwtRegisteredClaimNames.Jti,
                  Guid.NewGuid().ToString())
    };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(
                _configuration["Jwt:Key"]!));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GenerateRefreshToken()
    {
        return Guid.NewGuid().ToString();
    }
}