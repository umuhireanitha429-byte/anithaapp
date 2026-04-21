using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using anithaapp.Models;

namespace anithaapp.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<anithaapp.Models.jokes> jokes { get; set; } = default!;
        public DbSet<anithaapp.Models.Comment> Comments { get; set; } = default!;
    }
}
