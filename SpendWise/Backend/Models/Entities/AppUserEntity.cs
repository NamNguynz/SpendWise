using Microsoft.AspNetCore.Identity;

namespace SpendWise.Backend.Models.Entities
{
    public class AppUserEntity : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
