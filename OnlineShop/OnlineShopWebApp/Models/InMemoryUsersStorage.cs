using OnlineShopWebApp.Areas.Admin.Models;
using Serilog;
using System.Security.Principal;


namespace OnlineShopWebApp.Models
{
    public class InMemoryUsersStorage : IUsersStorage
    {
        private readonly List<UserAccount> _users = [];        

        public void Add(UserAccount user) 
        {
            user.Id = Guid.NewGuid();
            user.RegistrationDateTime = DateTime.Now;
            _users.Add(user); 
        }
        public List<UserAccount> GetAll()
        {
            return _users;           
        }
        public UserAccount GetByName(string login)
        {
            return _users.FirstOrDefault(user => user.Login == login);
        }
        public UserAccount GetById(Guid id)
        {
            return _users.FirstOrDefault(user => user.Id == id);
        }
        public void ChangePassword(string login, string newPassword)
        {
            var account = GetByName(login);
            account.Password = newPassword;
        }
        public void Update(UserAccount updatingUser)
        {
            var account = GetByName(updatingUser.Login);
            account.SurName = updatingUser.SurName;
            account.Name = updatingUser.Name;
            account.Phone = updatingUser.Phone;
        }

        public void ChangeRole(string login, string role)
        {
            var account = GetByName(login);            
            account.Role = role;
        }

        public string GetRole(string login)
        {
            var account = GetByName(login);          
            return account.Role;      
        }

        public void Delete(string login)
        {
            var account = GetByName(login);
            _users.Remove(account);
        }
    }
}
