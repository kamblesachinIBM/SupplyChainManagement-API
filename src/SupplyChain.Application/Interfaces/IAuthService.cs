using SupplyChain.Application.DTOs;

namespace SupplyChain.Application.Interfaces;

public interface IAuthService
{
    Task<AuthDto?> LoginAsync(string username, string password);
    Task<AuthDto> RegisterAsync(string username, string email, string password, string role);
}
