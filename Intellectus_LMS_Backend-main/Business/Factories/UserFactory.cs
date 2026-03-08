using Data.Entities;
using Domain.DTOs.Forms.Adds;
using Domain.DTOs.Forms.Edits;
using Domain.DTOs.Registrations;
using Domain.Models;

namespace Business.Factories;

public static class UserFactory
{
    // Create from registration form
    public static AppUser CreateFromRegistrationForm(UserRegistrationForm form, string imageId = null!)
    {
        return new AppUser
        {
            FirstName = form.FirstName,
            LastName = form.LastName,
            Email = form.Email,
            UserName = form.Email,
            PhoneNumber = form.PhoneNumber,
            JobTitle = form.JobTitle,
            Address = form.Address != null ? new AddressEntity
            {
                StreetName = form.Address.StreetName,
                City = form.Address.City,
                PostalCode = form.Address.PostalCode
            } : null,
            ImageId = imageId
        };
    }

    // Create from AddUserFormData
    public static AppUser CreateFromAddUserForm(AddUserFormData form)
    {
        var user = new AppUser
        {
            FirstName = form.FirstName,
            LastName = form.LastName,
            Email = form.Email,
            UserName = form.Email,
            PhoneNumber = form.PhoneNumber,
            JobTitle = form.JobTitle,
            // AddressId = form.AddressId ?? null,
            Address = form.AddressId == null && form.Address != null 
                ? new AddressEntity
                {
                    StreetName = form.Address?.StreetName,
                    City = form.Address?.City,
                    PostalCode = form.Address?.PostalCode
                }
                : null,
            // ImageId = form.ImageId ?? null,
            Image = form.ImageId == null && form.Image != null
                ? new ImageEntity
                {
                    ImageUrl = form.Image.ImageUrl,
                    AltText = form.Image.AltText,
                    UploadedAt = DateTime.UtcNow
                }
                : null
        };
        return user;
    }

    // Update existing user from EditUserFormData
    public static void UpdateFromEditUserForm(AppUser entity, EditUserFormData form)
    {
        entity.FirstName = form.FirstName;
        entity.LastName = form.LastName;
        entity.Email = form.Email;
        entity.PhoneNumber = form.PhoneNumber;
        entity.JobTitle = form.JobTitle;

        if (form.Address != null)
        {
            entity.Address = new AddressEntity
            {
                StreetName = form.Address.StreetName,
                City = form.Address.City,
                PostalCode = form.Address.PostalCode
            };
        }

        if (form.Image != null)
        {
            entity.Image = new ImageEntity
            {
                ImageUrl = form.Image.ImageUrl,
                AltText = form.Image.AltText,
                UploadedAt = DateTime.UtcNow
            };
            entity.ImageId = form.ImageId;
        }
    }

    // Map AppUser entity to User model
    public static User Create(AppUser entity)
    {
        return new User
        {
            Id = entity.Id,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            Email = entity.Email!,
            PhoneNumber = entity.PhoneNumber,
            JobTitle = entity.JobTitle,
            Image = entity.Image != null ? new Image
            {
                Id = entity.Image.Id!,
                ImageUrl = entity.Image.ImageUrl,
                AltText = entity.Image.AltText,
                UploadedAt = entity.Image.UploadedAt
            } : null,
            Address = entity.Address != null ? new Address
            {
                StreetName = entity.Address.StreetName,
                City = entity.Address.City,
                PostalCode = entity.Address.PostalCode
            } : null
        };
    }
}
