using OnlineShopWebApp.Areas.Admin.Models;
using OnlineShopWebApp.Interface;
using System.Reflection.Metadata;

namespace OnlineShopWebApp.Models
{
    public class InMemoryRolesStorage : IRolesStorage
    {
        List<Role> _roles = [];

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
            return _roles.FirstOrDefault(role =>role.Id == RoleId);
        }
    }
}
