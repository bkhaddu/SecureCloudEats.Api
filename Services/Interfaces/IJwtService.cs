using SecureCloudEats.Api.Models;

namespace SecureCloudEats.Api.Services.Interfaces;

public interface IJwtService
{
    string GenerateToken(AppUser user);
}