
using OnlineShopWebApp.Areas.Admin.Models;

namespace OnlineShopWebApp.Models
{
    public class UserAccount
    {
        public Guid Id { get; set; }
        public string Login { get; set; }
        public string SurName { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public string Phone { get; set; }
        public string Role { get; set; }
        public DateTime RegistrationDateTime { get; set; }

    }
}