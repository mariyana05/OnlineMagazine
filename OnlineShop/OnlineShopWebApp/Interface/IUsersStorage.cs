namespace OnlineShopWebApp.Models;
public interface IUsersStorage
{
    void Add(UserAccount user);
    List<UserAccount> GetAll();
    UserAccount GetByName(string name);
    UserAccount GetById(Guid id);
    void ChangePassword(string login, string password);
    void Update(UserAccount updatingUser);
}
