using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVCApp.Models;

namespace MVCApp.Data
{
    public class sqlcontext : IdentityDbContext
    {
        public sqlcontext(DbContextOptions<sqlcontext> options) : base(options) { }
        public DbSet<Produtclass> productclasses { get; set; }
    }
}
