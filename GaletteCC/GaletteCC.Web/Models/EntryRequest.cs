namespace GaletteCC.Web.Models
{
    public class EntryRequest
    {

        public required int Quantity { get; set; }

        public FoodRequest? Food { get; set; }            //leave null to log only calories

        public int Calories { get; set; }                 //only used when Food is null

        public Guid DailyEntriesId { get; set; }
    }
}
