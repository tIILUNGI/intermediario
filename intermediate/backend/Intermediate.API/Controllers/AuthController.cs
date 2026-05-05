using Intermediate.API.DTOs;
using Intermediate.API.Models.Entities;
using Intermediate.API.Repositories.Interfaces;
using Intermediate.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Intermediate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IAuthService _authService;
    private readonly ITokenService _tokenService;

    public AuthController(IUserRepository userRepository, IAuthService authService, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _authService = authService;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
    {
        if (await _userRepository.GetByEmailAsync(registerDto.Email) != null)
            return BadRequest("Email is already taken");

        var user = new User
        {
            Name = registerDto.Name,
            Email = registerDto.Email.ToLower(),
            Phone = registerDto.Phone,
            PasswordHash = _authService.HashPassword(registerDto.Password),
            Type = registerDto.Type
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        return new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Phone = user.Phone,
            Token = _tokenService.CreateToken(user),
            Type = user.Type.ToString(),
            IsVerified = user.IsVerified
        };
    }

    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
    {
        var user = await _userRepository.GetByEmailAsync(loginDto.Email.ToLower());

        if (user == null || !_authService.VerifyPassword(loginDto.Password, user.PasswordHash))
            return Unauthorized("Invalid email or password");

        return new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Phone = user.Phone,
            Token = _tokenService.CreateToken(user),
            Type = user.Type.ToString(),
            IsVerified = user.IsVerified
        };
    }
}
