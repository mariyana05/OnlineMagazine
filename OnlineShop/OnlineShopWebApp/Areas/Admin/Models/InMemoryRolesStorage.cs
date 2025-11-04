using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using OnlineShopWebApp.Interface;
using System.Xml.Linq;

namespace OnlineShopWebApp.Areas.Admin.Models
{
    public class InMemoryRolesStorage : IRolesStorage
    {
        List<Role> _roles = new List<Role>
        {
            new Role { Id = Guid.Parse("d290f1ee-6c54-4b01-90e6-d701748f0851"), Name = "Пользователь" },
            new Role { Id = Guid.Parse("d290f1ee-6c54-4b01-90e6-d701748f0852"), Name = "Администратор" }
        };      

        public List<Role> GetAll()
        {
            return _roles;
        }

        public void Add(Role role)
        {
            role.Id = Guid.NewGuid();
            _roles.Add(role);
        }

        public void Delete(Guid RoleId)
        {
            var existingRole = GetById(RoleId);
            if (existingRole != null)
            {
                _roles.Remove(existingRole);
            }
        }

        public Role? GetByName(string name)
        {
            return _roles.FirstOrDefault(role => role.Name == name);
        }

        public Role? GetById(Guid RoleId)
        {
            return _roles.FirstOrDefault(role => role.Id == RoleId);
        }
        public List<SelectListItem> GetRolesDropdownItems()
        {            
            return _roles.Select(r => new SelectListItem
            {
                Value = r.Name,
                Text = r.Name
            }).ToList();
        }
    }
}
