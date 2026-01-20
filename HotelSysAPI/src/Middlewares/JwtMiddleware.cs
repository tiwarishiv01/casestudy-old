using HotelSysAPI.src.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HotelSysAPI.src.Middlewares
{
    public class JwtMiddleware(RequestDelegate next)
    {
        private readonly RequestDelegate _next = next;

        public async Task Invoke(HttpContext context)
        {
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            if (!string.IsNullOrEmpty(token))
            {
                try
                {
                    var jwtTokenHandler = new JwtSecurityTokenHandler();
                    var jwtConfig = context.RequestServices.GetRequiredService<Microsoft.Extensions.Options.IOptions<HotelSysAPI.src.Configurations.JwtConfig>>().Value;
                    var key = Encoding.UTF8.GetBytes(jwtConfig.Secret);

                    jwtTokenHandler.ValidateToken(token, new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(key),
                        ValidateIssuer = true,
                        ValidIssuer = jwtConfig.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwtConfig.Audience,
                        ValidateLifetime = true,
                        ClockSkew = System.TimeSpan.Zero
                    }, out SecurityToken validatedToken);

                    var jwtToken = (JwtSecurityToken)validatedToken;
                    var claimsIdentity = new ClaimsIdentity(jwtToken.Claims, "jwt");
                    var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                    context.User = claimsPrincipal;
                }
                catch
                {
                    // Token validation failed
                }
            }

            await _next(context);
        }
    }
}