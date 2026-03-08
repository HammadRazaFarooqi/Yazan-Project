#region AuthService (Without Try/Catch)

    // using Business.Factories;
    // using Business.Helpers;
    // using Business.Interfaces;
    // using Business.Models;
    // using Data.Entities;
    // using Data.Interfaces;
    // using Domain.DTOs.Authentication;
    // using Domain.DTOs.Registrations;
    // using Microsoft.AspNetCore.Identity;
    //
    // namespace Business.Services;
    //
    // public class AuthService(
    //     UserManager<AppUser> userManager,
    //     /*SignInManager<AppUser> signInManager,*/
    //     RoleManager<IdentityRole> roleManager,
    //     JwtTokenGenerator jwtTokenGenerator,
    //     IRefreshTokenRepository refreshTokenRepository)
    //     : IAuthService
    // {
    //     private readonly UserManager<AppUser> _userManager = userManager;
    //     // private readonly SignInManager<AppUser> _signInManager = signInManager;
    //     private readonly RoleManager<IdentityRole> _roleManager = roleManager;
    //     private readonly JwtTokenGenerator _jwtTokenGenerator = jwtTokenGenerator;
    //     private readonly IRefreshTokenRepository _refreshTokenRepository = refreshTokenRepository;
    //
    //     #region Properties
    //
    //     // Set the number of days a signin refresh token is valid for, default is 7 for 7 days. Recommended: (7-30 days).
    //     private const int TokenExpiration = 7;
    //
    //     #endregion
    //     
    //     #region SignIn
    //
    //     public async Task<AuthServiceResult> SignInAsync(SignInFormData formData, string? ipAddress = null)
    //     {
    //         if (formData == null)
    //             return new AuthServiceResult
    //             {
    //                 Succeeded = false,
    //                 StatusCode = 400,
    //                 Error = "Form data cannot be null."
    //             };
    //
    //         var user = await _userManager.FindByEmailAsync(formData.Email);
    //         if (user == null)
    //             return new AuthServiceResult
    //             {
    //                 Succeeded = false,
    //                 StatusCode = 404,
    //                 Error = "User not found."
    //             };
    //
    //         var passwordValid = await _userManager.CheckPasswordAsync(user, formData.Password);
    //         if (!passwordValid)
    //             return new AuthServiceResult
    //             {
    //                 Succeeded = false,
    //                 StatusCode = 401,
    //                 Error = "Invalid credentials."
    //             };
    //
    //         // 1️⃣ Generate JWT
    //         var (token, expiration) = await _jwtTokenGenerator.GenerateTokenAsync(user);
    //
    //         // 2️⃣ Generate refresh token
    //         var refreshToken = new RefreshTokenEntity
    //         {
    //             UserId = user.Id,
    //             Token = Guid.NewGuid().ToString(),
    //             CreatedAt = DateTime.UtcNow,
    //             Expiration = DateTime.UtcNow.AddDays(TokenExpiration),
    //             CreatedByIp = ipAddress
    //         };
    //
    //         // 3️⃣ Save refresh token using repository
    //         await _refreshTokenRepository.AddAsync(refreshToken);
    //
    //         // 4️⃣ Return JWT + refresh token
    //         return new AuthServiceResult
    //         {
    //             Succeeded = true,
    //             StatusCode = 200,
    //             Token = token,
    //             Expiration = expiration,
    //             RefreshToken = refreshToken.Token
    //         };
    //     }
    //
    //     #endregion
    //
    //     #region SignUp
    //
    //     // public async Task<AuthServiceResult> SignUpAsync(SignUpFormData formData, string roleName = "Unassigned")
    //     // {
    //     //     if (formData == null)
    //     //         return new AuthServiceResult
    //     //         {
    //     //             Succeeded = false,
    //     //             StatusCode = 400,
    //     //             Error = "Form data cannot be null."
    //     //         };
    //     //
    //     //     var existingUser = await _userManager.FindByEmailAsync(formData.Email);
    //     //     if (existingUser != null)
    //     //         return new AuthServiceResult
    //     //         {
    //     //             Succeeded = false,
    //     //             StatusCode = 409,
    //     //             Error = "Email already exists."
    //     //         };
    //     //
    //     //     var user = new AppUser
    //     //     {
    //     //         FirstName = formData.FirstName,
    //     //         LastName = formData.LastName,
    //     //         UserName = formData.Email,
    //     //         Email = formData.Email
    //     //     };
    //     //
    //     //     var result = await _userManager.CreateAsync(user, formData.Password);
    //     //     if (!result.Succeeded)
    //     //         return new AuthServiceResult
    //     //         {
    //     //             Succeeded = false,
    //     //             StatusCode = 500,
    //     //             Error = string.Join("; ", result.Errors.Select(e => e.Description))
    //     //         };
    //     //
    //     //     if (!await _roleManager.RoleExistsAsync(roleName))
    //     //         await _roleManager.CreateAsync(new IdentityRole(roleName));
    //     //
    //     //     await _userManager.AddToRoleAsync(user, roleName);
    //     //
    //     //     return new AuthServiceResult
    //     //     {
    //     //         Succeeded = true,
    //     //         StatusCode = 201
    //     //     };
    //     // }
    //         
    //     public async Task<AuthServiceResult> SignUpAsync(UserRegistrationForm formData, string roleName = "Unassigned", string? imageId = null)
    //     {
    //         if (formData == null)
    //             return new AuthServiceResult
    //             {
    //                 Succeeded = false,
    //                 StatusCode = 400,
    //                 Error = "Form data cannot be null."
    //             };
    //         
    //         var existingUser = await _userManager.FindByEmailAsync(formData.Email);
    //         if (existingUser != null)
    //             return new AuthServiceResult
    //             {
    //                 Succeeded = false,
    //                 StatusCode = 409,
    //                 Error = "Email already exists."
    //             };
    //         
    //         // ✅ Use the factory to create the AppUser
    //         var user = UserFactory.CreateFromRegistrationForm(formData, imageId!);
    //         
    //         var result = await _userManager.CreateAsync(user, formData.Password);
    //         if (!result.Succeeded)
    //             return new AuthServiceResult
    //             {
    //                 Succeeded = false,
    //                 StatusCode = 500,
    //                 Error = string.Join("; ", result.Errors.Select(e => e.Description))
    //             };
    //         
    //         // Ensure the role exists and assign it
    //         if (!await _roleManager.RoleExistsAsync(roleName))
    //             await _roleManager.CreateAsync(new IdentityRole(roleName));
    //         
    //         await _userManager.AddToRoleAsync(user, roleName);
    //         
    //         return new AuthServiceResult
    //         {
    //             Succeeded = true,
    //             StatusCode = 201
    //         };
    //     }
    //
    //     #endregion
    //
    //     #region SignOut
    //
    //     public async Task<AuthServiceResult> SignOutAsync(string? refreshToken)
    //     {
    //         var tokenEntity = await _refreshTokenRepository.GetByTokenAsync(refreshToken!);
    //         if (tokenEntity != null)
    //         {
    //             await _refreshTokenRepository.DeleteTokenAsync(tokenEntity);
    //             await _refreshTokenRepository.SaveChangesAsync();
    //         }
    //
    //         return new AuthServiceResult
    //         {
    //             Succeeded = true,
    //             StatusCode = 200,
    //             Message = "Signed out successfully."
    //         };
    //     }
    //
    //     #endregion
    // }

#endregion

#region AuthService (With Try/Catch)

    using Business.Factories;
    using Business.Helpers;
    using Business.Interfaces;
    using Business.Models;
    using Data.Entities;
    using Data.Interfaces;
    using Domain.DTOs.Forms;
    using Domain.DTOs.Registrations;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.Logging;

    namespace Business.Services;

    public class AuthService(
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole> roleManager,
        JwtTokenGenerator jwtTokenGenerator,
        IRefreshTokenRepository refreshTokenRepository,
        ILogger<AuthService> logger)
        : IAuthService
    {
        private readonly UserManager<AppUser> _userManager = userManager;
        private readonly RoleManager<IdentityRole> _roleManager = roleManager;
        private readonly JwtTokenGenerator _jwtTokenGenerator = jwtTokenGenerator;
        private readonly IRefreshTokenRepository _refreshTokenRepository = refreshTokenRepository;
        private readonly ILogger<AuthService> _logger = logger;

        #region Properties

            private const int TokenExpiration = 7;
        
        #endregion

        #region SignIn
        
            public async Task<AuthServiceResult> SignInAsync(SignInFormData? formData, string? ipAddress = null)
            {
                if (formData == null)
                    return new AuthServiceResult { Succeeded = false, StatusCode = 400, Error = "Form data cannot be null." };

                try
                {
                    var user = await _userManager.FindByEmailAsync(formData.Email);
                    if (user == null)
                        return new AuthServiceResult { Succeeded = false, StatusCode = 404, Error = "User not found." };

                    var passwordValid = await _userManager.CheckPasswordAsync(user, formData.Password);
                    if (!passwordValid)
                        return new AuthServiceResult { Succeeded = false, StatusCode = 401, Error = "Invalid credentials." };

                    var (token, expiration) = await _jwtTokenGenerator.GenerateTokenAsync(user);

                    var refreshToken = new RefreshTokenEntity
                    {
                        UserId = user.Id,
                        Token = Guid.NewGuid().ToString(),
                        CreatedAt = DateTime.UtcNow,
                        Expiration = DateTime.UtcNow.AddDays(TokenExpiration),
                        CreatedByIp = ipAddress
                    };

                    await _refreshTokenRepository.AddAsync(refreshToken);

                    return new AuthServiceResult
                    {
                        Succeeded = true,
                        StatusCode = 200,
                        Token = token,
                        Expiration = expiration,
                        RefreshToken = refreshToken.Token
                    };
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error during sign-in for email: {Email}", formData.Email);
                    return new AuthServiceResult
                    {
                        Succeeded = false,
                        StatusCode = 500,
                        Error = "An unexpected error occurred during sign-in."
                    };
                }
            }
            
        #endregion

        #region SignUp
        
            public async Task<AuthServiceResult> SignUpAsync(UserRegistrationForm? formData, string roleName = "Unassigned", string? imageId = null)
            {
                if (formData == null)
                    return new AuthServiceResult { Succeeded = false, StatusCode = 400, Error = "Form data cannot be null." };

                try
                {
                    var existingUser = await _userManager.FindByEmailAsync(formData.Email);
                    if (existingUser != null)
                        return new AuthServiceResult { Succeeded = false, StatusCode = 409, Error = "Email already exists." };

                    var user = UserFactory.CreateFromRegistrationForm(formData, imageId!);

                    var result = await _userManager.CreateAsync(user, formData.Password);
                    if (!result.Succeeded)
                        return new AuthServiceResult
                        {
                            Succeeded = false,
                            StatusCode = 500,
                            Error = string.Join("; ", result.Errors.Select(e => e.Description))
                        };

                    if (!await _roleManager.RoleExistsAsync(roleName))
                        await _roleManager.CreateAsync(new IdentityRole(roleName));

                    await _userManager.AddToRoleAsync(user, roleName);

                    return new AuthServiceResult { Succeeded = true, StatusCode = 201 };
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error during sign-up for email: {Email}", formData.Email);
                    return new AuthServiceResult
                    {
                        Succeeded = false,
                        StatusCode = 500,
                        Error = "An unexpected error occurred during sign-up."
                    };
                }
            }
            
        #endregion

        #region SignOut
        
            public async Task<AuthServiceResult> SignOutAsync(string? refreshToken)
            {
                if (string.IsNullOrWhiteSpace(refreshToken))
                    return new AuthServiceResult { Succeeded = false, StatusCode = 400, Error = "Refresh token cannot be null." };

                try
                {
                    var tokenEntity = await _refreshTokenRepository.GetByTokenAsync(refreshToken);
                    if (tokenEntity != null)
                    {
                        await _refreshTokenRepository.DeleteTokenAsync(tokenEntity);
                        await _refreshTokenRepository.SaveChangesAsync();
                    }

                    return new AuthServiceResult { Succeeded = true, StatusCode = 200, Message = "Signed out successfully." };
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error during sign-out for token: {Token}", refreshToken);
                    return new AuthServiceResult
                    {
                        Succeeded = false,
                        StatusCode = 500,
                        Error = "An unexpected error occurred during sign-out."
                    };
                }
            }
            
        #endregion
    }

#endregion