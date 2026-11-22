
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/account")]
public class ParentRegistrationController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;

    public ParentRegistrationController(
        UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpPost("register-parent")]
    public async Task<IActionResult> RegisterParent(
        [FromBody] RegisterParentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new
            {
                message = "Email and password are required."
            });
        }

        var user = new IdentityUser
        {
            UserName = request.Email.Trim(),
            Email = request.Email.Trim()
        };

        var result = await _userManager.CreateAsync(
            user,
            request.Password
        );

        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                errors = result.Errors.Select(error => error.Description)
            });
        }

        var roleResult = await _userManager.AddToRoleAsync(
            user,
            "Parent"
        );

        if (!roleResult.Succeeded)
        {
            // Remove the newly created account if role assignment fails.
            await _userManager.DeleteAsync(user);

            return StatusCode(500, new
            {
                message = "The account could not be assigned the Parent role."
            });
        }

        return Ok(new
        {
            message = "Parent account created successfully."
        });
    }
}

public class RegisterParentRequest
{
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}
