using Business.Interfaces;
using Domain.DTOs.Forms;
using Domain.DTOs.Registrations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    private readonly IAuthService _authService = authService;

    #region SignIn

        [HttpPost("signin")]
        [AllowAnonymous]
        public async Task<IActionResult> SignIn([FromBody] SignInFormData formData)
        {
            if (formData == null)
                return BadRequest(new { Error = "Form data cannot be null." });

            string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            var result = await _authService.SignInAsync(formData, ipAddress);

            if (!result.Succeeded)
                return StatusCode(result.StatusCode, new { result.Error });

            return Ok(new
            {
                token = result.Token,
                expiration = result.Expiration,
                refreshToken = result.RefreshToken
            });
        }

    #endregion

    #region SignUp

        // [HttpPost("signup")]
        // [AllowAnonymous]
        // public async Task<IActionResult> SignUp([FromBody] SignUpFormData formData)
        // {
        //     if (formData == null)
        //         return BadRequest(new { Error = "Form data cannot be null." });
        //
        //     var result = await _authService.SignUpAsync(formData);
        //
        //     if (!result.Succeeded)
        //         return StatusCode(result.StatusCode, new { result.Error });
        //
        //     return StatusCode(result.StatusCode, new { Message = "User created successfully." });
        // }

        [HttpPost("signup")]
        [AllowAnonymous]
        public async Task<IActionResult> SignUp([FromBody] UserRegistrationForm formData)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.SignUpAsync(formData);

            if (!result.Succeeded)
                return StatusCode(result.StatusCode, new { result.Error });

            return StatusCode(result.StatusCode, new { Message = "User created successfully." });
        }

    #endregion

    #region SignOut

        // [HttpPost("signout")]
        // [Authorize]
        // public async Task<IActionResult> SignOut()
        // {
        //     var result = await _authService.SignOutAsync();
        //     return StatusCode(result.StatusCode, new { Message = "Signed out successfully." });
        // }
        
        [HttpPost("signout")]
        public async Task<IActionResult> SignOut([FromBody] SignOutFormData form)
        {
            if (string.IsNullOrEmpty(form.RefreshToken))
                return BadRequest(new { Error = "Refresh token is required." });

            var result = await _authService.SignOutAsync(form.RefreshToken);

            if (!result.Succeeded)
                return StatusCode(result.StatusCode, new { result.Error });

            return Ok(new { Message = "Signed out successfully." });
        }

    #endregion
}
