using OnlineShopWebApp.Areas.Admin.Models;
using Serilog;
using System.Security.Principal;


namespace OnlineShopWebApp.Models
{
    public class InMemoryUsersStorage : IUsersStorage
    {
        private readonly List<UserViewModel> _users = [];
        public void Add(UserViewModel user)
        {
            user.Id = Guid.NewGuid();
            user.RegistrationDateTime = DateTime.Now;
            _users.Add(user);
        }
        public void Add(Registration registration) 
        {
            var newUserAccount = new UserViewModel()
            {
                Id = Guid.NewGuid(),
                Login = registration.Login,
                SurName = registration.SurName,
                Name = registration.Name,
                Password = registration.Password,
                Phone = registration.Phone,
                Role = "Пользователь",
                RegistrationDateTime = DateTime.Now
            };           
            _users.Add(newUserAccount); 
        }
        public List<UserViewModel> GetAll()
        {
            return _users;           
        }
        public UserViewModel GetByName(string login)
        {
            return _users.FirstOrDefault(user => user.Login == login);
        }
        public UserViewModel GetById(Guid id)
        {
            return _users.FirstOrDefault(user => user.Id == id);
        }
        public void ChangePassword(string login, string newPassword)
        {
            var account = GetByName(login);
            account.Password = newPassword;
        }
        public void Update(UpdateUser updateUser)
        {
            var account = GetByName(updateUser.Login);
            account.SurName = updateUser.SurName;
            account.Name = updateUser.Name;
            account.Phone = updateUser.Phone;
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
