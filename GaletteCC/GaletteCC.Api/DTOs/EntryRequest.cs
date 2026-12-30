namespace GaletteCC.Api.DTOs
{
    public class EntryRequest
    {

        public required int Quantity { get; set; }

        public FoodRequest? Food { get; set; }            //leave null to log only calories

        public int Calories { get; set; }                 //only used when Food is null

        public int? Protein { get; set; } = 0;            //macros are only used when Food is null too

        public int? Carbs { get; set; } = 0;

        public int? Fats { get; set; } = 0;

        public Guid DailyEntriesId { get; set; }


        public void FillFromFood()                  //fills calories and macros from the food for this quantity (food value * quantity / food's reference quantity), does nothing if there's no food
        {
            if (Food == null || Food.RefQuantity == 0) { return; }

            Calories = (int)Math.Round((double)Food.Calories * Quantity / Food.RefQuantity);
            Protein = Scale(Food.Protein);
            Carbs = Scale(Food.Carbs);
            Fats = Scale(Food.Fats);
        }

        private int? Scale(int? value)              //one food value adjusted to this entry's quantity, stays null if the food didnt have it
        {
            if (value == null || Food == null || Food.RefQuantity == 0) { return value; }
            return (int)Math.Round((double)value.Value * Quantity / Food.RefQuantity);
        }

        public Entry ToEntry(Guid dailyEntriesId)           //copies the request into a new entry (with its own copy of the food)
        {
            Food? food = null;
            if (Food != null) { food = Food.ToFood(); }

            return new Entry
            {
                Quantity = Quantity,
                Food = food,
                Calories = Calories,
                Protein = Protein ?? 0,
                CarboHydrates = Carbs ?? 0,
                Fats = Fats ?? 0,
                DailyEntriesId = dailyEntriesId
            };
        }
    }
}
