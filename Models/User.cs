using Microsoft.AspNetCore.Identity;
using NetKubernets.Model;

namespace NetKubernets.Models;

public class User : IdentityUser
{
    public String?  Name { get; set; }

    public String? LastName { get; set; }

    public String? PhNumber { get; set; }
}

