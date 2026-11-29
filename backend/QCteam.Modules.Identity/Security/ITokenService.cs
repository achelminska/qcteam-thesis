using QCteam.Modules.Identity.Domain;

namespace QCteam.Modules.Identity.Security;

public interface ITokenService
{
    string GenerateToken(User user);
}