using Microsoft.AspNetCore.Mvc.Rendering;

namespace OnlineShopWebApp.Models
{
    public class CreateSchedule
    {
        public Doctor[] Doctors { get; set; }
        public List<SelectListItem> selectLists { get; set; }
    }
}
