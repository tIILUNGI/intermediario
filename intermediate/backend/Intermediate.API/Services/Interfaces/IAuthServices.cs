using Intermediate.API.Models.Entities;

namespace Intermediate.API.Services.Interfaces;

public interface ITokenService
{
    string CreateToken(User user);
}

public interface IAuthService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hashedPassword);
}
