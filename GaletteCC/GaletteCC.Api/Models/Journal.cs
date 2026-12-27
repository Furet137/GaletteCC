using Microsoft.EntityFrameworkCore;

namespace GaletteCC.Api.Models
{
    public class Journal
    {
        public Guid Id { get; set; }

        private List<DailyEntries> dailyEntries = new List<DailyEntries>();

        public IReadOnlyList<DailyEntries> DailyEntries          //read-only version of the list, EF loads the list through this
        {
            get { return dailyEntries.AsReadOnly(); }
        }

        public void AddDailyEntries(DailyEntries day)
        {
            dailyEntries.Add(day);
        }

        public bool RemoveDailyEntries(Guid id)                 //returns false if no day has this id
        {
            DailyEntries? day = dailyEntries.Find(d => d.Id == id);
            if (day == null) { return false; }

            dailyEntries.Remove(day);
            return true;
        }
        public Guid UserId { get; set; }
    }
}
