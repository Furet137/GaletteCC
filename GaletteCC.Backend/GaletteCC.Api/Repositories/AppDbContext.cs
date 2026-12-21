using Microsoft.EntityFrameworkCore;



namespace GaletteCC.Api.Repositories
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }        

        public DbSet<User> Users {  get; set; }             //Liste utilisateurs
    }
}
