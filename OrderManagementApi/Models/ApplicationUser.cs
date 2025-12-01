using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace OrderManagementApi.Models
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
