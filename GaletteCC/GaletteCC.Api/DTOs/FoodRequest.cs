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

        public Food ToFood()            //copies the request into a new food, with no user (set UserId after if it's a favorite)
        {
            return new Food
            {
                Name = Name,
                Protein = Protein,
                CarboHydrates = Carbs,
                Fats = Fats,
                RefQuantity = RefQuantity,
                Calories = Calories,
                UserId = null
            };
        }


    }
}
