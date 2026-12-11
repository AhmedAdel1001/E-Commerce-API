using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using E_Commerce.Application.DTOs.Identity;
using E_Commerce.Application.Services;
using E_Commerce.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace E_Commerce.Infrastructure.Services;

internal class AuthService(
    UserManager<ApplicationUser> userManager,
    IConfiguration configuration,
    IMapper mapper) : IAuthService
{
    public async Task<UserDto> LoginAsync(LoginDto loginDto)
    {
        var user = await userManager.FindByEmailAsync(loginDto.Email)
            ?? throw new UnauthorizedAccessException("Invalid email or password.");

        var isPasswordValid = await userManager.CheckPasswordAsync(user, loginDto.Password);
        if (!isPasswordValid)
            throw new UnauthorizedAccessException("Invalid email or password.");

        return new UserDto
        {
            Email = user.Email ?? string.Empty,
            DisplayName = user.DisplayName,
            Token = await GenerateJwtTokenAsync(user)
        };
    }

    public async Task<UserDto> RegisterAsync(RegisterDto registerDto)
    {
        if (await CheckEmailExistsAsync(registerDto.Email))
            throw new InvalidOperationException("Email is already registered.");

        var user = new ApplicationUser
        {
            DisplayName = registerDto.DisplayName,
            Email = registerDto.Email,
            UserName = registerDto.Email.Split('@')[0],
            PhoneNumber = registerDto.PhoneNumber
        };

        var result = await userManager.CreateAsync(user, registerDto.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException(errors);
        }

        return new UserDto
        {
            Email = user.Email ?? string.Empty,
            DisplayName = user.DisplayName,
            Token = await GenerateJwtTokenAsync(user)
        };
    }

    public async Task<bool> CheckEmailExistsAsync(string email)
        => await userManager.FindByEmailAsync(email) is not null;

    public async Task<UserDto> GetCurrentUserAsync(string email)
    {
        var user = await userManager.FindByEmailAsync(email)
            ?? throw new KeyNotFoundException("User not found.");

        return new UserDto
        {
            Email = user.Email ?? string.Empty,
            DisplayName = user.DisplayName,
            Token = await GenerateJwtTokenAsync(user)
        };
    }

    public async Task<AddressDto?> GetUserAddressAsync(string email)
    {
        var user = await userManager.Users
            .Include(u => u.Address)
            .FirstOrDefaultAsync(u => u.Email == email)
            ?? throw new KeyNotFoundException("User not found.");

        return user.Address is null ? null : mapper.Map<AddressDto>(user.Address);
    }

    public async Task<AddressDto> UpdateUserAddressAsync(string email, AddressDto addressDto)
    {
        var user = await userManager.Users
            .Include(u => u.Address)
            .FirstOrDefaultAsync(u => u.Email == email)
            ?? throw new KeyNotFoundException("User not found.");

        if (user.Address is null)
        {
            user.Address = mapper.Map<Address>(addressDto);
            user.Address.ApplicationUserId = user.Id;
        }
        else
        {
            mapper.Map(addressDto, user.Address);
        }

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException(errors);
        }

        return mapper.Map<AddressDto>(user.Address);
    }

    private async Task<string> GenerateJwtTokenAsync(ApplicationUser user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(ClaimTypes.Name, user.DisplayName)
        };

        var roles = await userManager.GetRolesAsync(user);
        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        var secretKey = configuration["Jwt:SecretKey"]
            ?? throw new InvalidOperationException("JWT SecretKey is not configured.");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var durationInDays = double.TryParse(configuration["Jwt:DurationInDays"], out var days) ? days : 7;

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddDays(durationInDays),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
