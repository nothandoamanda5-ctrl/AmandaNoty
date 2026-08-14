using Microsoft.AspNetCore.Identity;

namespace AmandaNoty.Models
{
    public class Officer : IdentityUser
    {
        public string? FullName { get; set; }
        public string? BadgeNumber { get; set; }
    }
}
