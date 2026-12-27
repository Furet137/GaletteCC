namespace GaletteCC.Api.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required string PasswordHash { get; set; }
        public Journal Journal { get; set; } = new Journal();
        public List<Food> Favorites { get; set; } = new List<Food>(); 
        public User() { }
        public User (string name)
        {
            Name = name;
        }
    }
}
