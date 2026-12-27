namespace GaletteCC.Web.Models
{
    public class JournalResponse
    {
        public Guid Id { get; set; }

        public List<DailyEntriesResponse> DailyEntries { get; set; } = new List<DailyEntriesResponse>();
    }
}
