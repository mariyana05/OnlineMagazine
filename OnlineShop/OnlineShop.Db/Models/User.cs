using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Db.Models
{
    public class User : IdentityUser
    {
        public string SurName { get; set; }
        public string Name { get; set; }
        public DateTime RegistrationDateTime { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;
       
    }
}
