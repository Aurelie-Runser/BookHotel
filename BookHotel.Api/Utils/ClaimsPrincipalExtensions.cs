using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace BookHotelApi.Utils
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetUserIdFromToken(this ClaimsPrincipal user)
        {
            var id = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            id ??= user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            if (id == null)
                throw new UnauthorizedAccessException("Votre compte n'a pas été trouvé.");

            return int.Parse(id);
        }
    }
}
