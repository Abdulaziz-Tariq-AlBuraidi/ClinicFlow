using System;
using ClinicFlow.Models;
using Microsoft.AspNetCore.Identity;

namespace ClinicFlow.Helpers;

public class AdminSeeder
{
    public static async Task SeedAdminUserAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<AppUser>>();

        var adminEmail = app.Configuration["SeedAdmin:Email"]!;
        var adminPassword = app.Configuration["SeedAdmin:Password"]!;

        var user = await userManager.FindByEmailAsync(adminEmail);

        if (user is not null) return;

        user = new AppUser
        {
            Email = adminEmail,
            UserName = adminEmail,
            DoctorId = null
        };

        var result = await userManager.CreateAsync(user, adminPassword);

        if (!result.Succeeded)
        {
            var errors = string.Join("; ",
                result.Errors.Select(e => e.Description));

            throw new Exception(
                $"Failed to seed admin user: {errors}");
        }

        result = await userManager.AddToRoleAsync(
            user, AppRoles.APP_ADMIN.ToString());

        if (!result.Succeeded)
        {
            var errors = string.Join("; ",
                result.Errors.Select(e => e.Description));

            throw new Exception(
                $"Failed to assign admin role: {errors}");
        }
    }
}