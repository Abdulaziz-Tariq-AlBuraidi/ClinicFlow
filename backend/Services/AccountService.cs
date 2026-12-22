using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ClinicFlow.DTOs;
using ClinicFlow.Helpers;
using ClinicFlow.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ClinicFlow.Services;

public class AccountService
{
    private readonly JwtOptions options;
    private readonly UserManager<AppUser> userManager;
    private readonly SignInManager<AppUser> signInManager;
    private readonly ClinicFlowContext context;
    private readonly ProfilePhotoStorage photos;

    private static readonly SemaphoreSlim PhotoChanges = new(1);

    public AccountService(
        IOptions<JwtOptions> options,
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        ClinicFlowContext context,
        ProfilePhotoStorage photos
    )
    {
        this.options = options.Value;
        this.userManager = userManager;
        this.signInManager = signInManager;
        this.context = context;
        this.photos = photos;
    }

    // Login
    public async Task<AccountTokenDto> LoginAsync(AccountLoginDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);

        if (user is null)
        {
            throw new Exception("Invalid email or password!!");
        }

        var result = await signInManager.CheckPasswordSignInAsync(
            user, dto.Password, lockoutOnFailure: false);

        if (!result.Succeeded)
        {
            throw new Exception("Invalid email or password!!");
        }

        return await GenerateTokenAsync(user);
    }

    // Create Account
    public async Task<AccountReadDto> CreateAsync(AccountCreateDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);

        if (user is not null)
        {
            throw new Exception("Account already exists!!");
        }

        if (!await userManagerRoleExistsAsync(dto.Role))
        {
            throw new Exception("Invalid role!!");
        }

        if (dto.Role == AppRoles.DOCTOR.ToString())
        {
            if (dto.DoctorId is null)
            {
                throw new Exception(
                    "DoctorId is required for doctor accounts!!");
            }

            var doctorExists = await context.Doctors
                .AnyAsync(d => d.Id == dto.DoctorId);

            if (!doctorExists)
            {
                throw new Exception("Doctor not found!!");
            }
        }
        else if (dto.DoctorId is not null)
        {
            throw new Exception(
                "DoctorId is only allowed for doctor accounts!!");
        }

        user = new AppUser
        {
            Email = dto.Email,
            UserName = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            DoctorId = dto.DoctorId
        };

        var result = await userManager.CreateAsync(
            user, dto.Password);

        if (!result.Succeeded)
        {
            throw new Exception("Failed to create user!!");
        }

        result = await userManager.AddToRoleAsync(
            user, dto.Role);

        if (!result.Succeeded)
        {
            throw new Exception("Failed to assign user to role!!");
        }

        return new AccountReadDto
        {
            Id = user.Id,
            Email = user.Email!,
            PhoneNumber = user.PhoneNumber,
            Role = dto.Role,
            DoctorId = user.DoctorId
        };
    }

    // Validate Role
    private async Task<bool> userManagerRoleExistsAsync(string role)
    {
        if (!Enum.GetNames<AppRoles>().Contains(role))
        {
            return false;
        }

        return await context.Roles
            .AnyAsync(r => r.Name == role);
    }

    // Delete Account
    public async Task<bool> DeleteAsync(string id)
    {
        await PhotoChanges.WaitAsync();

        try
        {
            var user = await userManager.FindByIdAsync(id);

            if (user is null)
            {
                return false;
            }

            var result = await userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                throw new Exception("Failed to delete user!!");
            }

            photos.Delete(user.PhotoFileName);

            return true;
        }
        finally
        {
            PhotoChanges.Release();
        }
    }

    // Get Profile Photo
    public async Task<(Stream Content, string ContentType)?> GetPhotoAsync(
        string id,
        CancellationToken cancellationToken)
    {
        await PhotoChanges.WaitAsync(cancellationToken);

        try
        {
            var user = await userManager.FindByIdAsync(id);

            return user is null
                ? null
                : photos.Open(user.PhotoFileName);
        }
        finally
        {
            PhotoChanges.Release();
        }
    }

    // Replace Profile Photo
    public async Task<PhotoUpdateResult> ReplacePhotoAsync(
        string id,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        var extension =
            ProfilePhotoStorage.GetValidatedExtension(file);

        if (extension is null)
        {
            return PhotoUpdateResult.InvalidImage;
        }

        await PhotoChanges.WaitAsync(cancellationToken);

        try
        {
            var user = await userManager.FindByIdAsync(id);

            if (user is null)
            {
                return PhotoUpdateResult.AccountNotFound;
            }

            var fileName = await photos.SaveAsync(
                file, extension, cancellationToken);

            await SetPhotoFileNameAsync(user, fileName);

            return PhotoUpdateResult.Updated;
        }
        finally
        {
            PhotoChanges.Release();
        }
    }

    // Remove Profile Photo
    public async Task<bool> RemovePhotoAsync(
        string id,
        CancellationToken cancellationToken)
    {
        await PhotoChanges.WaitAsync(cancellationToken);

        try
        {
            var user = await userManager.FindByIdAsync(id);

            if (user is null)
            {
                return false;
            }

            if (user.PhotoFileName is not null)
            {
                await SetPhotoFileNameAsync(user, null);
            }

            return true;
        }
        finally
        {
            PhotoChanges.Release();
        }
    }

    // Update Photo Reference
    private async Task SetPhotoFileNameAsync(
        AppUser user,
        string? fileName)
    {
        var previousFileName = user.PhotoFileName;

        user.PhotoFileName = fileName;

        try
        {
            var result = await userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    "Failed to update the account photo.");
            }
        }
        catch
        {
            photos.Delete(fileName);
            throw;
        }

        photos.Delete(previousFileName);
    }

    // Photo Update Result
    public enum PhotoUpdateResult
    {
        Updated,
        InvalidImage,
        AccountNotFound
    }

    // Generate JWT Token
    private async Task<AccountTokenDto> GenerateTokenAsync(
        AppUser user)
    {
        var roles = await userManager.GetRolesAsync(user);

        var role = roles.FirstOrDefault() ?? "";

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
            new Claim(ClaimTypes.Role, role)
        };

        var expiresAt = DateTime.Now.AddMinutes(
            options.AccessTokenMinutes);

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(options.SigningKey)),
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        var tokenStr = new JwtSecurityTokenHandler()
            .WriteToken(token);

        return new AccountTokenDto
        {
            Token = tokenStr,
            ExpiresAt = expiresAt
        };
    }
}