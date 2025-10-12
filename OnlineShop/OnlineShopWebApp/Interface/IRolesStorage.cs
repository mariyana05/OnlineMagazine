using OnlineShopWebApp.Areas.Admin.Models;

namespace OnlineShopWebApp.Interface
{
    public interface IRolesStorage
    {
        List<Role> GetAll();
        Role? GetByName(string roleName);
        Role? GetById(Guid RoleId);
        void Add(Role role);
        void Delete(Guid RoleId);
    }
}
