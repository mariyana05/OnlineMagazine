namespace OnlineShopWebApp.Models
{
    public class InMemoryUsersStorage : IUsersStorage
    {
        private List<User> _users = new List<User>();
        public void Add(User user) 
        {  
            _users.Add(user); 
        }
    }
}
