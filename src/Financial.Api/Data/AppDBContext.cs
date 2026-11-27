using Microsoft.EntityFrameworkCore;

namespace Financial.Api.Data;

public class AppDBContext : DbContext
{
    public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
    {
    }
}