namespace Uapa.Test.Application.Application.Security
{
    public interface IJwtTokenService
    {
        string CreateToken(string userId, string username, IEnumerable<string>? roles = null);
    }
}
