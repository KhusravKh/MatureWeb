using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Northwind.Mvc.Controllers;

public class RolesController(
    ILogger<RolesController> logger,
    RoleManager<IdentityRole> roleManager,
    UserManager<IdentityUser> userManager)
    : Controller
{
    private const string AdminRole = "Administrators";
    private const string UserEmail = "test@example.com";

    private void LogIdentityResult(
        IdentityResult result, string message)
    {
        if (result.Succeeded)
        {
            logger.LogInformation(message);
        }
        else
        {
            foreach (IdentityError error in result.Errors)
            {
                logger.LogError(error.Description);
            }
        }
    }

    public async Task<IActionResult> Index()
    {
        if (!await roleManager.RoleExistsAsync(AdminRole))
        {
            await roleManager.CreateAsync(new IdentityRole(AdminRole));
        }

        IdentityUser? user = await userManager.FindByEmailAsync(UserEmail);
        if (user == null)
        {
            user = new();
            user.UserName = UserEmail;
            user.Email = UserEmail;
            IdentityResult result = await userManager.CreateAsync(
                user, "Pa$$w0rd");
            LogIdentityResult(result,
                $"User {user.UserName} created successfully.");
        }

        if (!user.EmailConfirmed)
        {
            string token = await userManager
                .GenerateEmailConfirmationTokenAsync(user);
            IdentityResult result = await userManager
                .ConfirmEmailAsync(user, token);
            LogIdentityResult(result,
                $"User {user.UserName} email confirmed successfully.");
        }

        if (!await userManager.IsInRoleAsync(user, AdminRole))
        {
            IdentityResult result = await userManager
                .AddToRoleAsync(user, AdminRole);
            LogIdentityResult(result,
                $"User {user.UserName} added to {AdminRole} successfully.");
        }

        return Redirect("/");
    }
}