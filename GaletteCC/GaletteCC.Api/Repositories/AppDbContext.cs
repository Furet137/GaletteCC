using Microsoft.EntityFrameworkCore;



namespace GaletteCC.Api.Repositories
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }        

        public DbSet<User> Users {  get; set; }             //Global User List

        public DbSet<Food> Foods { get; set; }          // Global Food List

        public DbSet<Entry> Entries { get; set; } //Global Entry List

        public DbSet<DailyEntries> DailyEntries { get; set; } //Global Daily entries list

        public DbSet<Journal> Journals { get; set; } // Global journal list

        public DbSet<Cat> Cats { get; set; }                 //global cat list

        public DbSet<UserCat> UserCats { get; private set; }            //global cats list (associated to a user)

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DailyEntries>().HasIndex(d => new { d.JournalId, d.Date }).IsUnique();
        }
    }
}
