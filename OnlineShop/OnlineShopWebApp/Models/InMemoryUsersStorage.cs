using OnlineShopWebApp.Areas.Admin.Models;


namespace OnlineShopWebApp.Models
{
    public class InMemoryUsersStorage : IUsersStorage
    {
        private readonly List<UserAccount> _users = [];        

        public void Add(UserAccount user) 
        {
            _users.Add(user); 
        }
        public List<UserAccount> GetAll()
        {
            return _users;           
        }
        public UserAccount GetByName(string name)
        {
            return _users.FirstOrDefault(user => user.Name == name);
        }
        public UserAccount GetById(Guid id)
        {
            return _users.FirstOrDefault(user => user.Id == id);
        }
    }
}
