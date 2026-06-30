using LicensingPortal.Domain.Entities;
using LicensingPortal.Web.Areas.Admin.ViewModels;
using LicensingPortal.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace LicensingPortal.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = AdminPolicyNames.SecurityManage)]
[EnableRateLimiting("Admin")]
public class RolesController : Controller
{
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<PortalUser> _userManager;

    public RolesController(
        RoleManager<IdentityRole> roleManager,
        UserManager<PortalUser> userManager)
    {
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var roles = await _roleManager.Roles
            .AsNoTracking()
            .OrderBy(r => r.Name)
            .ToListAsync();

        return View(roles);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError(string.Empty, "Rol adı zorunludur.");
            return View();
        }

        var result = await _roleManager.CreateAsync(new IdentityRole(name.Trim()));
        if (result.Succeeded)
        {
            return RedirectToAction(nameof(Index));
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View();
    }

    public async Task<IActionResult> Edit(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role == null)
        {
            return NotFound();
        }

        return View(role);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, string name)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role == null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError(string.Empty, "Rol adı zorunludur.");
            return View(role);
        }

        role.Name = name.Trim();
        var result = await _roleManager.UpdateAsync(role);
        if (result.Succeeded)
        {
            return RedirectToAction(nameof(Index));
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(role);
    }

    public async Task<IActionResult> Delete(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role == null)
        {
            return NotFound();
        }

        return View(role);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role == null)
        {
            return NotFound();
        }

        var result = await _roleManager.DeleteAsync(role);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(role);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ManageUsers(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role == null)
        {
            return NotFound();
        }

        var usersInRole = new List<PortalUser>();
        var usersNotInRole = new List<PortalUser>();

        foreach (var user in await _userManager.Users.AsNoTracking().OrderBy(u => u.Email).ToListAsync())
        {
            if (await _userManager.IsInRoleAsync(user, role.Name!))
            {
                usersInRole.Add(user);
            }
            else
            {
                usersNotInRole.Add(user);
            }
        }

        var model = new ManageRoleUsersViewModel
        {
            RoleId = role.Id,
            RoleName = role.Name!,
            Members = usersInRole,
            NonMembers = usersNotInRole
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ManageUsers(string id, string[] selectedUserIds, string action)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role == null)
        {
            return NotFound();
        }

        foreach (var userId in selectedUserIds ?? Array.Empty<string>())
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                continue;
            }

            if (action == "Add")
            {
                if (!await _userManager.IsInRoleAsync(user, role.Name!))
                {
                    await _userManager.AddToRoleAsync(user, role.Name!);
                }
            }
            else if (action == "Remove")
            {
                if (await _userManager.IsInRoleAsync(user, role.Name!))
                {
                    await _userManager.RemoveFromRoleAsync(user, role.Name!);
                }
            }
        }

        return RedirectToAction(nameof(ManageUsers), new { id });
    }
}
