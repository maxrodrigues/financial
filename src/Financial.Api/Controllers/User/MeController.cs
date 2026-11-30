using System.Security.Claims;
using Financial.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Financial.Api.Controllers.User;

[ApiController]
[Route("v1/api/personal/me")]
public class MeController(AppDBContext context) : ControllerBase
{
    [HttpGet, Authorize]
    public async Task<IActionResult> Me()
    {
        var userId = int.Parse(User.FindFirstValue("sub") ?? "0");
        if (userId == 0) return Unauthorized();
        
        var me = await context.Users.FindAsync(userId);
        return Ok(me);
    }
}