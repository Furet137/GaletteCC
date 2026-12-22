using System.ComponentModel.DataAnnotations;

namespace GaletteCC.Api.DTOs
{
    public class LoginRequest
    {
        [Required]
        public string Name { get; set; } = "";
        [Required]
        public string Password { get; set; } = "";
    }
}
