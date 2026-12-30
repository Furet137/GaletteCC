namespace GaletteCC.Web.Models
{
    public class UserCatResponse
    {
        public int CatId { get; set; }

        public string Name { get; set; } = "";

        public string Rarity { get; set; } = "";

        public int Found { get; set; }

        public DateOnly Discovered { get; set; }
    }
}
