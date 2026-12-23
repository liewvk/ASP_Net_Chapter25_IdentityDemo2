using Microsoft.AspNetCore.Identity;

namespace IdentityDemo.Services;

public static class DemoRoleSeeder
{
    public const string AdminRole = "Administrator";

    public static async Task SeedAsync(WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
            return;

        var email = app.Configuration["DemoAdmin:Email"];
        if (string.IsNullOrWhiteSpace(email))
            return;

        using var scope = app.Services.CreateScope();
        var roles = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();

        var user = await users.FindByEmailAsync(email);
        if (user is null)
            throw new InvalidOperationException(
                "Register the configured demo account first.");

        if (!await roles.RoleExistsAsync(AdminRole))
        {
            var result = await roles.CreateAsync(
                new IdentityRole(AdminRole));
            Check(result);
        }

        if (!await users.IsInRoleAsync(user, AdminRole))
        {
            var result = await users.AddToRoleAsync(
                user, AdminRole);
            Check(result);
        }
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(
                string.Join("; ", result.Errors
                    .Select(e => e.Description)));
    }
}

