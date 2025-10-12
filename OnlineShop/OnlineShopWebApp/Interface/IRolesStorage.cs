using OnlineShopWebApp.Models;
namespace OnlineShopWebApp.Interface
{
    public interface IRolesStorage
    {
        void Delete(Guid RoleId);
        List<Role> GetAll();
        Role? GetById(Guid RoleId);
        void Add(Guid RoleId, Role role);        
    }
}
