using Microsoft.AspNetCore.Identity;

public class TmsUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

    public string IdNumber { get; set; } = string.Empty;
}
