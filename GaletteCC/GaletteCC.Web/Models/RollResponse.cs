namespace GaletteCC.Web.Models
{
    public class RollResponse
    {
        public CatResponse Cat { get; set; } = new CatResponse();          //the cat that was rolled

        public UserResponse User { get; set; } = new UserResponse();        //the user's updated state after the roll

        public bool IsSuccess { get; set; } = false;

    }
}
