namespace OnlineShopWebApp.Models
{
    public class InMemoryUsersStorage : IUsersStorage
    {
        private readonly List<User> _users = [];
        

        public void Add(User user) 
        {  
            _users.Add(user); 
        }
        public User GetById(string userId)
        {
            return _users.FirstOrDefault(user => user.Id == userId);           
        }

    }
}
