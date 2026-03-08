using Business.Models;
using Data.Entities;
using Domain.DTOs.Forms;
using Domain.DTOs.Registrations;

namespace Business.Interfaces;

public interface IAuthService
{
    Task<AuthServiceResult> SignInAsync(SignInFormData formData, string? ipAddress = null);
    // Task<AuthServiceResult> SignUpAsync(SignUpFormData formData, string roleName = "Unassigned");

    Task<AuthServiceResult> SignUpAsync(UserRegistrationForm formData, string roleName = "Unassigned",
        string? imageId = null);

    Task<AuthServiceResult> SignOutAsync(string refreshToken);
}