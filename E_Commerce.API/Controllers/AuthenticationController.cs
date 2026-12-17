using System.Security.Claims;
using E_Commerce.Application.DTOs;
using E_Commerce.Application.DTOs.Identity;
using E_Commerce.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthenticationController(IAuthService authService) : ControllerBase
{
    [HttpPost("Login")]
    public async Task<ActionResult<ApiResponse<UserDto>>> Login([FromBody] LoginDto loginDto)
    {
        try
        {
            var user = await authService.LoginAsync(loginDto);
            return Ok(ApiResponse<UserDto>.Success(user, "Login successful."));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ApiResponse<UserDto>.Fail(401, ex.Message));
        }
    }

    [HttpPost("Register")]
    public async Task<ActionResult<ApiResponse<UserDto>>> Register([FromBody] RegisterDto registerDto)
    {
        try
        {
            var user = await authService.RegisterAsync(registerDto);
            return Ok(ApiResponse<UserDto>.Success(user, "Registration successful."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<UserDto>.Fail(400, ex.Message));
        }
    }

    [HttpGet("emailexists")]
    public async Task<ActionResult<ApiResponse<bool>>> CheckEmailExists([FromQuery] string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return BadRequest(ApiResponse<bool>.Fail(400, "Email is required."));

        var exists = await authService.CheckEmailExistsAsync(email);
        return Ok(ApiResponse<bool>.Success(exists, "Email check completed."));
    }

    [Authorize]
    [HttpGet("CurrentUser")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetCurrentUser()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrEmpty(email))
            return Unauthorized(ApiResponse<UserDto>.Fail(401, "Unauthorized user."));

        try
        {
            var user = await authService.GetCurrentUserAsync(email);
            return Ok(ApiResponse<UserDto>.Success(user, "Current user retrieved successfully."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<UserDto>.Fail(404, ex.Message));
        }
    }

    [Authorize]
    [HttpGet("Address")]
    public async Task<ActionResult<ApiResponse<AddressDto>>> GetUserAddress()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrEmpty(email))
            return Unauthorized(ApiResponse<AddressDto>.Fail(401, "Unauthorized user."));

        var address = await authService.GetUserAddressAsync(email);
        if (address is null)
            return NotFound(ApiResponse<AddressDto>.Fail(404, "User address not found."));

        return Ok(ApiResponse<AddressDto>.Success(address, "Address retrieved successfully."));
    }

    [Authorize]
    [HttpPut("Address")]
    public async Task<ActionResult<ApiResponse<AddressDto>>> UpdateUserAddress([FromBody] AddressDto addressDto)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrEmpty(email))
            return Unauthorized(ApiResponse<AddressDto>.Fail(401, "Unauthorized user."));

        var updatedAddress = await authService.UpdateUserAddressAsync(email, addressDto);
        return Ok(ApiResponse<AddressDto>.Success(updatedAddress, "Address updated successfully."));
    }
}
