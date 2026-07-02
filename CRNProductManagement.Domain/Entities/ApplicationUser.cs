using Microsoft.AspNetCore.Identity;

namespace CRNProductManagement.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}