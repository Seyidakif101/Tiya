using Microsoft.AspNetCore.Identity;

namespace Simulation_29.Models
{
    public class AppUser:IdentityUser
    {
        public string Fullname { get; set; } = string.Empty;
    }
}
