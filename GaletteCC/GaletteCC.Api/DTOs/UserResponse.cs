namespace GaletteCC.Api.DTOs
{
    public class UserResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public int Rolls { get; set; }

        public DateOnly LastEntry { get; set; }
    }
}
