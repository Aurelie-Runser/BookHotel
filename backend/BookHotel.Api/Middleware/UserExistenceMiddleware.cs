using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using BookHotelApi.Services;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace BookHotelApi.Middleware
{
    public class UserExistenceMiddleware
    {
        private readonly RequestDelegate _next;

        public UserExistenceMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, UserService userService)
        {
            var user = context.User;

            // Si l'utilisateur n'est pas authentifié → laisser passer
            if (!user.Identity?.IsAuthenticated ?? true)
            {
                await _next(context);
                return;
            }

            // Lire le userId du token
            string? id = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                      ?? user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            if (id == null || !int.TryParse(id, out int userId))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { message = "Token invalide." });
                return;
            }

            // Vérification en BDD
            var dbUser = userService.GetUserRoleById(userId);

            if (dbUser == null)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { message = "Votre compte n'existe pas." });
                return;
            }

            // Vérification du rôle token = role BDD
            string? tokenRole = user.FindFirst(ClaimTypes.Role)?.Value;
            if (tokenRole != null && tokenRole != dbUser.Role!.RoleName)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new { message = "Rôle invalide." });
                return;
            }

            // Tout est bon → continuer
            await _next(context);
        }
    }
}