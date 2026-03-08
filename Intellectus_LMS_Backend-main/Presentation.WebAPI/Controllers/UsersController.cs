using Business.Interfaces;
using Domain.DTOs.Forms.Adds;
using Domain.DTOs.Forms.Edits;
// using Microsoft.AspNetCore.Authorization; // COMMENTED OUT
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebAPI.Controllers;

[ApiController]
// [Authorize] // COMMENTED OUT
[Route("api/[controller]")]
public class UsersController(IUserService userService) : ControllerBase
{
    private readonly IUserService _userService = userService;

    #region Create

        [HttpPost("admin")]
        // [Authorize(Roles = "Administrator")] // COMMENTED OUT
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddUser([FromForm] AddUserFormData? formData)
        {
            if (formData == null)
                return BadRequest(new { Error = "Form data cannot be null." });

            var result = await _userService.AddUserAsync(formData);

            return !result.Succeeded 
                ? StatusCode(result.StatusCode, new { result.Error }) 
                : StatusCode(201, new { Message = "User created successfully." });
        }

    #endregion

    #region Read

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 6)
        {
            var result = await _userService.GetAllUsersAsync(page, pageSize);

            return !result.Succeeded 
                ? StatusCode(result.StatusCode, new { result.Error }) 
                : Ok(result.Result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var result = await _userService.GetUserByIdAsync(id);

            if (!result.Succeeded || result.Result == null)
                return StatusCode(result.StatusCode, new { result.Error });

            return Ok(result.Result.First());
        }
        
        // TODO: Get by Name, Get By E-Mail, Get By Role

    #endregion

    #region Update

        [HttpPut("{id}")]
        // [Authorize(Roles = "Student")] // COMMENTED OUT
        public async Task<IActionResult> Update(
            string id,
            [FromBody] EditUserFormData formData)
        {
            var result = await _userService.UpdateUserAsync(id, formData);

            return !result.Succeeded 
                ? StatusCode(result.StatusCode, new { result.Error }) 
                : Ok(new { Message = "User updated successfully." });
        }

    #endregion

    #region Delete

        [HttpDelete("{id}")]
        // [Authorize(Roles = "Administrator")] // COMMENTED OUT
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _userService.DeleteUserAsync(id);

            if (!result.Succeeded)
                return StatusCode(result.StatusCode, new { result.Error });

            return NoContent();
        }

    #endregion

    #region Roles

        [HttpPost("{id}/roles")]
        // [Authorize(Roles = "Administrator")] // COMMENTED OUT
        public async Task<IActionResult> AddRole(
            string id,
            [FromQuery] string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return BadRequest(new { Error = "Role name cannot be empty." });

            var result = await _userService.UpdateUserRoleAsync(id, roleName);

            return !result.Succeeded 
                ? StatusCode(result.StatusCode, new { result.Error }) 
                : Ok(new { Message = "Role added successfully." });
        }

    #endregion
}