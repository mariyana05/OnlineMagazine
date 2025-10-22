using Microsoft.AspNetCore.Mvc.Rendering;
using OnlineShopWebApp.Interface;

namespace OnlineShopWebApp.Models
{
    public class InMemoryShiftStorage : IShiftStorage
    {
        List<Shift> _shifts = new List<Shift>
        {
            new Shift { Id = Guid.Parse("2e4f1f77-3a31-44d7-8a7a-1841de1a2134"), Name = "Первая смена", StartTime = new TimeSpan(8, 0, 0)},
            new Shift { Id = Guid.Parse("a90fae56-1d4b-4e23-b1e9-5f78fe3dbf9a"), Name = "Вторая смена", StartTime = new TimeSpan(14, 0, 0)},
            new Shift { Id = Guid.Parse("7d136319-2e6c-4900-9cf3-3efa8e76cb3c"), Name = "Больничный"},
            new Shift { Id = Guid.Parse("58b90f5a-7696-4d9d-a0f0-72cc8573c17b"), Name = "Отпуск"},
            new Shift { Id = Guid.Parse("8a7d5c36-4e0f-4fcb-9f8b-3c123e7a9b1d"), Name = "Отгул"},
        };
        public List<SelectListItem> GetShiftDropDownItems()
        {
            return _shifts.Select(shift => new SelectListItem
            {
                Value = shift.Name,
                Text = shift.Name,
            }).ToList();
        }
    }
}
