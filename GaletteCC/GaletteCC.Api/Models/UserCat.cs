namespace GaletteCC.Api.Models
{
    public class UserCat
    {
        public int Id { get; set; }

        public Guid UserId { get; set; }
        public User User { get; set; }

        public int CatId { get; set; }
        public Cat Cat { get; set; }

        public int Found {  get; set; }

        public DateOnly Discovered { get; init; }

    }
}
