using System.Diagnostics;
using System.Linq.Expressions;
using Business.Factories;
using Business.Interfaces;
using Business.Models;
using Business.Utilities;
using Data.Entities;
using Data.Interfaces;
using Domain.DTOs.Forms.Adds;
using Domain.DTOs.Forms.Edits;
using Domain.DTOs.Registrations;
using Domain.Extensions;
using Domain.Models;
using Microsoft.AspNetCore.Identity;

namespace Business.Services;

public class UserService(IUserRepository userRepository, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager, IAddressRepository addressRepository) : IUserService
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly UserManager<AppUser> _userManager = userManager;
    private readonly RoleManager<IdentityRole> _roleManager = roleManager;
    private readonly IAddressRepository _addressRepository = addressRepository;

    #region CRUD
        #region Create
            #region CreateUser
                public async Task<UserServiceResult> CreateUserAsync(SignUpFormData? formData, string roleName = "Unassigned")
                {
                    if (formData == null)
                        return new UserServiceResult { Succeeded = false, StatusCode = 400, Error = "Form data cannot be null." };

                    var existsResult = await _userRepository.ExistsAsync(u => u.NormalizedEmail == formData.Email.ToUpperInvariant());
                    if (!existsResult.Succeeded)
                        return new UserServiceResult { Succeeded = false, StatusCode = 500, Error = existsResult.Error ?? "Error checking if email exists." };

                    if (existsResult.Result)
                        return new UserServiceResult { Succeeded = false, StatusCode = 409, Error = "Email already exists." };

                    try
                    {
                        var userEntity = formData.MapTo<AppUser>();
                        userEntity.UserName = formData.Email;

                        var createResult = await _userManager.CreateAsync(userEntity, formData.Password);
                        if (!createResult.Succeeded)
                            return new UserServiceResult { Succeeded = false, StatusCode = 500, Error = string.Join("; ", createResult.Errors.Select(e => e.Description)) };

                        var addToRoleResult = await _userManager.AddToRoleAsync(userEntity, roleName);
                        if (!addToRoleResult.Succeeded)
                            return new UserServiceResult { Succeeded = false, StatusCode = 500, Error = "User created, but not added to role." };

                        return new UserServiceResult { Succeeded = true, StatusCode = 201 };
                    }
                    catch (Exception ex)
                    {
                        return new UserServiceResult { Succeeded = false, StatusCode = 500, Error = ex.Message };
                    }
                }
            #endregion
            
            #region AddUser
                public async Task<UserServiceResult> AddUserAsync(AddUserFormData? formData, string roleName = "Unassigned", string? generatedPassword = null)
                {
                    if (formData == null)
                        return new UserServiceResult { Succeeded = false, StatusCode = 400, Error = "Form data cannot be null." };

                    var existsResult = await _userRepository.ExistsAsync(u => u.NormalizedEmail == formData.Email.ToUpperInvariant());
                    if (!existsResult.Succeeded)
                        return new UserServiceResult { Succeeded = false, StatusCode = 500, Error = existsResult.Error ?? "Error checking if email exists." };

                    if (existsResult.Result)
                        return new UserServiceResult { Succeeded = false, StatusCode = 409, Error = "Email already exists." };

                    try
                    {
                        var userEntity = UserFactory.CreateFromAddUserForm(formData);
                        userEntity.UserName = formData.Email;

                        if (string.IsNullOrWhiteSpace(generatedPassword))
                            generatedPassword = PasswordHelper.GenerateRandomPassword();

                        var createResult = await _userManager.CreateAsync(userEntity, generatedPassword);
                        if (!createResult.Succeeded)
                            return new UserServiceResult { Succeeded = false, StatusCode = 500, Error = string.Join("; ", createResult.Errors.Select(e => e.Description)) };

                        var addToRoleResult = await _userManager.AddToRoleAsync(userEntity, roleName);
                        if (!addToRoleResult.Succeeded)
                            return new UserServiceResult { Succeeded = false, StatusCode = 500, Error = "User created, but not added to role." };

                        // TODO: send email with password and info, if password was generated
                        return new UserServiceResult { Succeeded = true, StatusCode = 201 };
                    }
                    catch (Exception ex)
                    {
                        return new UserServiceResult { Succeeded = false, StatusCode = 500, Error = ex.Message };
                    }
                }
            #endregion
        #endregion
        
        #region Read
                public async Task<UserServiceResult> GetAllUsersAsync(int page = 1, int pageSize = 6)
                {
                    // Calculate the number of records to skip for paging
                    int skip = (page - 1) * pageSize;

                    var response = await _userRepository.GetAllAsync(
                        orderByDecending: true,
                        sortBy: s => s.FirstName!,
                        where: null,
                        includes: new Expression<Func<AppUser, object>>[]
                        {
                            x => x.Image!,
                            x => x.Address!
                        },
                        skip: skip, 
                        take: pageSize // Limit the number of results based on pageSize
                    );

                    var users = response.Result?.Select(appUser => appUser.MapTo<User>()).ToList();

                    return new UserServiceResult
                    {
                        Succeeded = true,
                        StatusCode = 200,
                        Result = users
                    };
                }
        
            #region Read Extended
                public async Task<UserServiceResult> GetUserByEmailAsync(string email)
                {
                    var result = await _userRepository.GetAsync(u => u.Email == email);

                    if (!result.Succeeded || result.Result == null)
                    {
                        return new UserServiceResult
                        {
                            Succeeded = false,
                            StatusCode = result.StatusCode,
                            Error = result.Error ?? "User not found.",
                            Result = null
                        };
                    }

                    return new UserServiceResult
                    {
                        Succeeded = true,
                        StatusCode = 200,
                        Result = new List<User> { result.Result }
                    };
                }
                
                public async Task<UserServiceResult> GetUserByIdAsync(string id)
                {
                    var result = await _userRepository.GetAsync(u => u.Id == id);

                    if (!result.Succeeded || result.Result == null)
                    {
                        return new UserServiceResult
                        {
                            Succeeded = false,
                            StatusCode = result.StatusCode,
                            Error = result.Error ?? "User not found.",
                            Result = null
                        };
                    }

                    return new UserServiceResult
                    {
                        Succeeded = true,
                        StatusCode = 200,
                        Result = new List<User> { result.Result }
                    };
                }
            #endregion
        #endregion
        
        #region Update
            public async Task<UserServiceResult> UpdateUserAsync(string userId, EditUserFormData formData)
            {
                if (formData == null!)
                    return new UserServiceResult { Succeeded = false, StatusCode = 400, Error = "Form data cannot be null." };

                var userResult = await _userRepository.GetEntityAsync(
                    u => u.Id == userId,
                    x => x.Address!,
                    x => x.Image!
                );

                if (!userResult.Succeeded || userResult.Result == null)
                    return new UserServiceResult { Succeeded = false, StatusCode = 404, Error = "User not found." };

                var existingUser = userResult.Result;

                try
                {
                    await _userRepository.BeginTransactionAsync();

                    // Apply updates via factory
                    UserFactory.UpdateFromEditUserForm(existingUser, formData);

                    var result = await _userManager.UpdateAsync(existingUser);
                    if (result.Succeeded)
                    {
                        await _userRepository.CommitTransactionAsync();
                        return new UserServiceResult { Succeeded = true, StatusCode = 200 };
                    }
                    else
                    {
                        await _userRepository.RollbackTransactionAsync();
                        return new UserServiceResult
                        {
                            Succeeded = false,
                            StatusCode = 500,
                            Error = string.Join("; ", result.Errors.Select(e => e.Description))
                        };
                    }
                }
                catch (Exception ex)
                {
                    await _userRepository.RollbackTransactionAsync();
                    return new UserServiceResult { Succeeded = false, StatusCode = 500, Error = ex.Message };
                }
            }
        #endregion
        
        #region Delete
            public async Task<UserServiceResult> DeleteUserAsync(string userId)
            {
                if (string.IsNullOrWhiteSpace(userId))
                    return new UserServiceResult { Succeeded = false, StatusCode = 400, Error = "User ID cannot be null or empty." };

                try
                {
                    await _userRepository.BeginTransactionAsync();

                    var user = await _userManager.FindByIdAsync(userId);
                    if (user == null)
                    {
                        await _userRepository.RollbackTransactionAsync();
                        return new UserServiceResult { Succeeded = false, StatusCode = 404, Error = "User not found." };
                    }

                    var result = await _userManager.DeleteAsync(user);
                    if (result.Succeeded)
                    {
                        await _userRepository.CommitTransactionAsync();
                        return new UserServiceResult { Succeeded = true, StatusCode = 200 };
                    }
                    else
                    {
                        await _userRepository.RollbackTransactionAsync();
                        return new UserServiceResult { Succeeded = false, StatusCode = 500, Error = "Failed to delete user." };
                    }
                }
                catch (Exception ex)
                {
                    await _userRepository.RollbackTransactionAsync();
                    Debug.WriteLine(ex.Message);
                    return new UserServiceResult { Succeeded = false, StatusCode = 500, Error = ex.Message };
                }
            }
        #endregion
    #endregion
    
    #region Extras
        public async Task<int> GetUserCountAsync()
        {
            return await _userRepository.CountAsync(); // or GetUserCountAsync if you added that shortcut
        }
        
        public async Task<UserServiceResult> UpdateUserRoleAsync(string userId, string newRole)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return new UserServiceResult { Succeeded = false, StatusCode = 404, Error = "User not found." };

            // Remove all existing roles (optional, if you want a single role)
            var roles = await _userManager.GetRolesAsync(user);
            var removeResult = await _userManager.RemoveFromRolesAsync(user, roles);
            if (!removeResult.Succeeded)
                return new UserServiceResult { Succeeded = false, StatusCode = 500, Error = "Failed to remove old roles." };

            var addResult = await _userManager.AddToRoleAsync(user, newRole);
            if (!addResult.Succeeded)
                return new UserServiceResult { Succeeded = false, StatusCode = 500, Error = "Failed to add new role." };

            // Sync JobTitle manually
            user.JobTitle = newRole;
            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
                return new UserServiceResult { Succeeded = false, StatusCode = 500, Error = "Failed to update JobTitle." };

            return new UserServiceResult { Succeeded = true, StatusCode = 200 };
        }

        public async Task<string> GetDisplayNameAsync(string? username)
        {
            if (username == null)
                return "";
        
            var user = await _userManager.FindByNameAsync(username);
            return user == null ? "" : $"{user.FirstName} {user.LastName}";
        }
    #endregion
}