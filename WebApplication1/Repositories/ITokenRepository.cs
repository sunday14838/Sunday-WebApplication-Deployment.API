using Microsoft.AspNetCore.Identity;

namespace WebApplication1.Repositories
{
    public interface ITokenRepository
    {
        string CreateJwtToken(IdentityUser user, List<string> roles);
    }
}
