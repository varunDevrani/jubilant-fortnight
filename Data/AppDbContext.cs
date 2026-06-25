using day10.Entities;
using Microsoft.EntityFrameworkCore;

namespace day10.Data;


public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
    {
        
    }

    public DbSet<User> Users {get; set;}
    public DbSet<RefreshToken> RefreshTokens {get; set;}
    public DbSet<TokenFamily> TokenFamilies {get; set;}
}