#region Version 1

    // using System.IdentityModel.Tokens.Jwt;
    // using System.Security.Claims;
    // using System.Text;
    // using Microsoft.AspNetCore.Identity;
    // using Microsoft.Extensions.Configuration;
    // using Microsoft.IdentityModel.Tokens;
    // using Data.Entities;
    //
    // namespace Business.Helpers
    // {
    //     public class JwtTokenGenerator(IConfiguration configuration, UserManager<AppUser> userManager)
    //     {
    //         #region Properties
    //
    //             // Set the number of minutes a signin JWT token is valid for, default is 5 for 5 minutes. Recommended: (5-15 min).
    //             // private const int JwtExpirationMinutes = 5;
    //             // JwtExpirationMinutes isn't in use, because the time is set in the JwtSettings section in appsettings.json
    //             
    //         #endregion
    //         
    //         public (string Token, DateTime Expiration) GenerateToken(AppUser user)
    //         {
    //             var jwtSettings = configuration.GetSection("JwtSettings");
    //             var secretKey = jwtSettings["SecretKey"];
    //             var issuer = jwtSettings["Issuer"];
    //             var audience = jwtSettings["Audience"];
    //             var expirationMinutes = int.Parse(jwtSettings["ExpirationMinutes"]!);
    //
    //             var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
    //             var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    //
    //             var roles = userManager.GetRolesAsync(user).Result; // sync is okay here
    //             var claims = new List<Claim>
    //             {
    //                 new Claim(JwtRegisteredClaimNames.Sub, user.Id),
    //                 new Claim(JwtRegisteredClaimNames.Email, user.Email!),
    //                 new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
    //                 new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}")
    //             };
    //
    //             claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
    //
    //             var expiration = DateTime.UtcNow.AddMinutes(expirationMinutes);
    //
    //             var token = new JwtSecurityToken(
    //                 issuer: issuer,
    //                 audience: audience,
    //                 claims: claims,
    //                 expires: expiration,
    //                 signingCredentials: creds
    //             );
    //
    //             var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
    //             return (tokenString, expiration);
    //         }
    //     }
    // }

#endregion

#region Version 2

    using System.IdentityModel.Tokens.Jwt;
    using System.Security.Claims;
    using System.Text;
    using Data.Entities;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.Configuration;
    using Microsoft.IdentityModel.Tokens;

    namespace Business.Helpers
    {
        public class JwtTokenGenerator
        {
            private readonly IConfiguration _configuration;
            private readonly UserManager<AppUser> _userManager;

            public JwtTokenGenerator(
                IConfiguration configuration,
                UserManager<AppUser> userManager)
            {
                _configuration = configuration;
                _userManager = userManager;
            }

            public async Task<(string Token, DateTime Expiration)> GenerateTokenAsync(AppUser user)
            {
                // Read JWT settings
                var jwtSettings = _configuration.GetSection("JwtSettings");
                var secretKey = jwtSettings["SecretKey"]!;
                var issuer = jwtSettings["Issuer"];
                var audience = jwtSettings["Audience"];
                var expirationMinutes = int.Parse(jwtSettings["ExpirationMinutes"]!);

                // Create signing credentials
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                // Get user roles (ASYNC – no blocking)
                var roles = await _userManager.GetRolesAsync(user);

                // Base claims
                var claims = new List<Claim>
                {
                    new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                    new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}")
                };

                // Role claims
                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }

                // Expiration
                var expiration = DateTime.UtcNow.AddMinutes(expirationMinutes);

                // Create token
                var token = new JwtSecurityToken(
                    issuer: issuer,
                    audience: audience,
                    claims: claims,
                    expires: expiration,
                    signingCredentials: creds
                );

                var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

                return (tokenString, expiration);
            }
        }
    }

#endregion