using Financial.Api.Data;
using Financial.Api.Models;
using Financial.Api.Requests;
using Financial.Api.Requests.Auth;
using Financial.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Financial.Api.Controllers.Auth;

[ApiController]
[Route("v1/api/auth/[controller]")]
public class RegisterController(AppDBContext context, IPasswordHash passwordHash) : ControllerBase
{
    [HttpPost, AllowAnonymous]
    public async Task<ActionResult> Register([FromBody] RegisterRequest request)
    {
        var password = passwordHash.Hash(request.Password);
        
        var user = new Users
        {
            Name = request.Name,
            Email = request.Email,
            Password = password
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        return Created();
    }
}