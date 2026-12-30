namespace GaletteCC.Web.Models
{
    public class DailyEntriesResponse
    {
        public Guid Id { get; set; }

        public DateOnly Date { get; set; }

        public int TotalCalories { get; set; }

        public int? TotalProtein { get; set; }

        public int? TotalCarbs { get; set; }

        public int? TotalFats { get; set; }

        public List<EntryResponse> Entries { get; set; } = new List<EntryResponse>();
    }
}
