using IdentityDemo.Models;
using IdentityDemo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityDemo.Controllers;

[Authorize(Roles = DemoRoleSeeder.AdminRole)]
public class AdminController : Controller
{
    private readonly UserManager<IdentityUser> _users;

    public AdminController(UserManager<IdentityUser> users)
    {
        _users = users;
    }

    public async Task<IActionResult> Index()
    {
        var total = await _users.Users.CountAsync();
        var admins = await _users.GetUsersInRoleAsync(
            DemoRoleSeeder.AdminRole);

        var model = new AdminDashboardViewModel
        {
            TotalUsers = total,
            Administrators = admins.Count
        };
        return View(model);
    }
}

