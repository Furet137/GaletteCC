namespace GaletteCC.Api.Models
{
    public class DailyEntries
    {
        public Guid Id { get; set; }


        public List<Entry> Entries { get; set; } = new List<Entry>();

        public DateOnly Date { get; set; }          //forced to put date and journal id reference in here rather than using dictionnary inside journal because entity framework doesnt like dictionnaries

        public Guid JournalId { get; set; }
        public Journal Journal { get; set; }

        public int TotalCalories          //sum of the entries when they were loaded, otherwise the stored value
        {
            get
            {
                if (Entries == null || Entries.Count == 0) { return field; }          //field = the value stored in the TotalCalories column

                int total = 0;
                foreach (Entry entry in Entries)
                {
                    total += entry.Calories;
                }
                return total;
            }
            set { field = value; }
        }

        //the macro totals work the same way as TotalCalories
        public int? TotalProtein
        {
            get
            {
                if (Entries == null || Entries.Count == 0) { return field; }

                int total = 0;
                foreach (Entry entry in Entries)
                {
                    total += entry.Protein ?? 0;          //null counts as 0
                }
                return total;
            }
            set { field = value; }
        } = 0;

        public int? TotalCarboHydrates
        {
            get
            {
                if (Entries == null || Entries.Count == 0) { return field; }

                int total = 0;
                foreach (Entry entry in Entries)
                {
                    total += entry.CarboHydrates ?? 0;          //null counts as 0
                }
                return total;
            }
            set { field = value; }
        } = 0;

        public int? TotalFats
        {
            get
            {
                if (Entries == null || Entries.Count == 0) { return field; }

                int total = 0;
                foreach (Entry entry in Entries)
                {
                    total += entry.Fats ?? 0;          //null counts as 0
                }
                return total;
            }
            set { field = value; }
        } = 0;
    }
}
