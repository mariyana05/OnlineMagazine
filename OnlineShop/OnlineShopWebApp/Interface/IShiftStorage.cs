using Microsoft.AspNetCore.Mvc.Rendering;

namespace OnlineShopWebApp.Interface
{
    public interface IShiftStorage
    {
        List<SelectListItem> GetShiftDropDownItems();
    }
}