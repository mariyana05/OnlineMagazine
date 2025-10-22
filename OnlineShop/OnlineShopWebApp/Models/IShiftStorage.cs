using Microsoft.AspNetCore.Mvc.Rendering;

namespace OnlineShopWebApp.Models
{
    public interface IShiftStorage
    {
        List<SelectListItem> GetShiftDropDownItems();
    }
}