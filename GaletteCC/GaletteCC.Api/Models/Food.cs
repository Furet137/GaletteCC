namespace GaletteCC.Api.Models
{
    public class Food
    {
        public Guid Id { get; set; }

        public string? Name { get; set; } = "";

        public int? Protein { get; set; } = null;

        public int? CarboHydrates {  get; set; } = null;

        public int? Fats { get; set; } = null;

        public required int RefQuantity { get; set; }

        public required int Calories { get; set; }          //calories for RefQuantity

        public required Guid? UserId { get; set; }
    }
}
