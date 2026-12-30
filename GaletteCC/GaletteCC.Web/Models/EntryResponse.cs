namespace GaletteCC.Web.Models
{
    public class EntryResponse
    {
        public Guid Id { get; set; }

        public int Quantity { get; set; }

        public int Calories { get; set; }

        public int? Protein { get; set; }

        public int? Carbs { get; set; }

        public int? Fats { get; set; }

        public FoodResponse? Food { get; set; }           //null for entries logged with only calories
    }
}
