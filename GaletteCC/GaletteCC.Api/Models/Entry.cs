namespace GaletteCC.Api.Models
{
    public class Entry
    {
        public Guid Id { get; set; }

        public required int Quantity {  get; set; }

        public Food? Food { get; set; }             //null for entries logged with only calories

        public int Calories { get; set; }          //stored, calculated once when the entry is created (or typed in directly if there's no food)

        public int? Protein { get; set; } = 0;          //macros for the quantity eaten, stored like Calories (Food only has them for RefQuantity)

        public int? CarboHydrates { get; set; } = 0;

        public int? Fats { get; set; } = 0;

        public Guid DailyEntriesId { get; set; }
    }
}
