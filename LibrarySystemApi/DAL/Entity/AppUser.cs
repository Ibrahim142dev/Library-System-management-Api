using Microsoft.AspNetCore.Identity;

namespace LibrarySystemApi.DAL.Entity
{
    public class AppUser : IdentityUser
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
    }
}
