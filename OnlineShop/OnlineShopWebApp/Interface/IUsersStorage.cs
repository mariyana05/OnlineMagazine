using OnlineShopWebApp.Areas.Admin.Models;

namespace OnlineShopWebApp.Models;
public interface IUsersStorage
{
    void Add(Registration user);
    void Add(UserAccount user);
    void Delete(string login);
    List<UserAccount> GetAll();
    UserAccount GetByName(string name);
    UserAccount GetById(Guid id);
    void ChangePassword(string login, string password);
    void Update(UpdateUser updateUser);
    void ChangeRole(string login, string role);
    string GetRole(string login);
}
