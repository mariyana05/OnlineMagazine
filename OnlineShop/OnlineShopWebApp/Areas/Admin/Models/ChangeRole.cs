using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace OnlineShopWebApp.Areas.Admin.Models
{
    public class ChangeRole
    {
        public string Login { get; set; }

        public string Role { get; set; }
        [ValidateNever]
        public List<SelectListItem> RolesList { get; set; }
    }
}
