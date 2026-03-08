using Business.Models;
using Domain.DTOs.Forms.Adds;
using Domain.DTOs.Forms.Edits;
using Domain.DTOs.Registrations;

namespace Business.Interfaces;

public interface IUserService
{
    Task<UserServiceResult> CreateUserAsync(SignUpFormData formData, string roleName = "Unassigned");
    Task<UserServiceResult> AddUserAsync(AddUserFormData? formData, string roleName = "Unassigned", string? generatedPassword = null);
    Task<UserServiceResult> GetAllUsersAsync(int page = 1, int pageSize = 6);
    Task<UserServiceResult> GetUserByEmailAsync(string email);
    Task<UserServiceResult> GetUserByIdAsync(string id);
    Task<UserServiceResult> UpdateUserAsync(string userId, EditUserFormData formDataData);
    Task<UserServiceResult> UpdateUserRoleAsync(string userId, string newRole);
    Task<UserServiceResult> DeleteUserAsync(string userId);
    
    Task<int> GetUserCountAsync();
    Task<string> GetDisplayNameAsync(string? username);
}