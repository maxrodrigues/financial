using Financial.Api.Data;
using Financial.Api.Requests.Auth;
using Financial.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Financial.Api.Controllers.Auth;

[ApiController]
[Route("v1/api/auth/[controller]")]
public class LoginController(AppDBContext context, IPasswordHash passwordHash, IJwtService jwtService): ControllerBase
{
    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> Login([FromBody]LoginRequest request)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == request.Username);
        if (user == null) 
            throw new InvalidOperationException("User not found");
        
        if (! passwordHash.Verify(request.Password, user.Password))
            throw new InvalidOperationException("Password doesn't match");

        var token = jwtService.GenerateToken(user.Id.ToString(),  user.Email, "Admin");
        
        return Ok(new { token });
    }
}