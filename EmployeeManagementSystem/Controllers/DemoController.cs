using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace EmployeeManagementSystem.Controllers;

public class DemoController(IConfiguration config, UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn) : Controller
{
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login()
    {
        if (!config.GetValue<bool>("DEMO_MODE")) return NotFound();
        var user = await users.FindByEmailAsync("demo@employees.example");
        if (user is null) return StatusCode(503);
        await signIn.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Employees");
    }
}
