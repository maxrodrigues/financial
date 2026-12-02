using System.Security.Claims;
using Financial.Api.Data;
using Financial.Api.DTO.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Financial.Api.Controllers.Account;

[ApiController]
[Route("v1/api/[controller]")]
public class CreateAccountController(AppDBContext context) : ControllerBase
{
    [HttpPost, Authorize]
    public async Task<ActionResult> CreateAccount ([FromBody] CreateAccountRequest request)
    {
        var account = new Models.Account
        {
            Name = request.Name,
            Type = request.Type,
            InitialBalance = request.InitialBalance,
            Institution = request.Institution,
            UserId = int.Parse(User.FindFirstValue("sub") ?? "0")
        };
        
        context.Account.Add(account);
        await context.SaveChangesAsync();
        
        return Created();
    }
}