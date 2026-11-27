using Financial.Api.Data;
using Financial.Api.Requests.Auth;
using Financial.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Financial.Api.Controllers.Auth;

[ApiController]
public class LoginController(AppDBContext context, IPasswordHash passwordHash): ControllerBase
{
    [HttpPost("v1/api/login")]
    public async Task<IActionResult> Login([FromBody]LoginRequest request)
    {
        var user = context.Users.FirstOrDefault(u => u.Email == request.Username);
        if (user == null) 
            throw new InvalidOperationException("User not found");
        
        if (! passwordHash.Verify(request.Password, user.Password))
            throw new InvalidOperationException("Password doesn't match");
        
        return Ok(user);
    }
}