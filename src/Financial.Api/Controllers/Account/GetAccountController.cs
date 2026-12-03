using System.Security.Claims;
using Financial.Api.Data;
using Financial.Api.DTO.Account;
using Financial.Api.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Financial.Api.Controllers.Account;

[ApiController]
[Route("v1/api/[controller]")]
public class GetAccountController(AppDBContext context) : ControllerBase
{
    [HttpGet, Authorize]
    public async Task<IActionResult> Get()
    {
        var userId = int.Parse(User.FindFirstValue("sub") ?? "0");

        var accounts = from a in await context.Account.Where(a => a.IsActive).Where(a => a.UserId == userId)
                .ToListAsync()
            select new GetAllAccountsResponse()
            {
                Name = a.Name,
                Type = a.Type.ToString(),
                Institution = a.Institution,
                InitialBalance = a.InitialBalance,
            };
        
        return Ok(new {message = "Constas listadas com sucesso!", data = accounts});
    }
}

//eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxIiwiZW1haWwiOiJ0ZXN0QHRlc3QuY29tIiwianRpIjoiNmVjYWM2YTUtYTNmOC00OWIwLThjMGItZjdmMjY3MTBlYzAzIiwicm9sZSI6IkFkbWluIiwibmJmIjoxNzk2MzMxNjI5LCJleHAiOjE3OTYzMzUyMjksImlzcyI6IkZpbmFuY2lhbC5BcGkiLCJhdWQiOiJGaW5hbmNpYWwuQXBpLkNsaWVudCJ9.OrXJJifZPzqSiwryUmyfICEK64MUuySmAYwgAQPNqh4