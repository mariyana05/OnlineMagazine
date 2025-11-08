//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using OnlineShopWebApp.Interface;
//using System.Xml.Linq;

//namespace OnlineShopWebApp.Areas.Admin.Models
//{
//    public class InMemoryRolesStorage : IRolesStorage
//    {
//        List<Role> _roles = new List<Role>
//        {
//            new Role { Id = Guid.Parse("8e6bf7f3-fac9-4f08-8d80-e5481a4864e3"), Name = "User" },
//            new Role { Id = Guid.Parse("d48a6f81-37b8-48b8-95f8-2fb8b284b1db"), Name = "Admin" }
//        };      

//        public List<Role> GetAll()
//        {
//            return _roles;
//        }

//        public void Add(Role role)
//        {
//            role.Id = Guid.NewGuid();
//            _roles.Add(role);
//        }

//        public void Delete(Guid RoleId)
//        {
//            var existingRole = GetById(RoleId);
//            if (existingRole != null)
//            {
//                _roles.Remove(existingRole);
//            }
//        }

//        public Role? GetByName(string name)
//        {
//            return _roles.FirstOrDefault(role => role.Name == name);
//        }

//        public Role? GetById(Guid RoleId)
//        {
//            return _roles.FirstOrDefault(role => role.Id == RoleId);
//        }
//        public List<SelectListItem> GetRolesDropdownItems()
//        {            
//            return _roles.Select(r => new SelectListItem
//            {
//                Value = r.Name,
//                Text = r.Name
//            }).ToList();
//        }
//    }
//}
