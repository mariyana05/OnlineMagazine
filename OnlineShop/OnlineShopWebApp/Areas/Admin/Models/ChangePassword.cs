using System.ComponentModel.DataAnnotations;

namespace OnlineShopWebApp.Areas.Admin.Models
{
    public class ChangePassword
    {
        public string Name { get; set; }        
        public string Password { get; set; }
    }
}
