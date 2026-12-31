namespace GaletteCC.Web.Models
{
    public class EntryCreationResponse
    {
        public EntryResponse Entry { get; set; } = new EntryResponse();         //the entry that was created

        public UserResponse User { get; set; } = new UserResponse();            //the user's updated state after adding the entry

        public bool AddedRolls { get; set; } = false;                           //true if adding this entry gave the user rolls
    }
}
