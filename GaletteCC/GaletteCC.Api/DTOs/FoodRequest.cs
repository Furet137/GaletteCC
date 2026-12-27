namespace GaletteCC.Api.DTOs
{
    public class FoodRequest
    {
        public string? Name {  get; set; }

        public int? Protein { get; set; }

        public int? Carbs {  get; set; }

        public int? Fats { get; set; }
        public int RefQuantity { get; set; }

        public required int Calories { get; set; }


    }
}
