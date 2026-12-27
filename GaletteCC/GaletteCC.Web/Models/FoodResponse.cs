namespace GaletteCC.Web.Models
{
    public class FoodResponse
    {
        public Guid Id { get; set; }

        public string? Name {  get; set; }

        public int? Protein { get; set; }

        public int? Carbs {  get; set; }

        public int? Fats { get; set; }
        public int RefQuantity { get; set; }

        public int Calories { get; set; }
    }
}
