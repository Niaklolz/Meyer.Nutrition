using Microsoft.AspNetCore.Identity;

namespace Meyer.Nutrition.Web.Data;

public sealed class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }
}
