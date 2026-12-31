namespace GaletteCC.Api.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required string PasswordHash { get; set; }
        public Journal Journal { get; set; } = new Journal();
        public List<Food> Favorites { get; set; } = new List<Food>();
        public List<UserCat> UserCats { get; set; } = new List<UserCat>();
        public DateOnly LastEntry {  get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public int Rolls{ get; set; } = 3;
        public User() { }
    }
}
