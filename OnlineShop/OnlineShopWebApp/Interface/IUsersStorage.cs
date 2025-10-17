using OnlineShopWebApp.Areas.Admin.Models;

namespace OnlineShopWebApp.Models;
public interface IUsersStorage
{
    void Add(UserAccount user);
    void Delete(string login);
    List<UserAccount> GetAll();
    UserAccount GetByName(string name);
    UserAccount GetById(Guid id);
    void ChangePassword(string login, string password);
    void Update(UserAccount updatingUser);
    void ChangeRole(string login, string role);
    string GetRole(string login);
}
