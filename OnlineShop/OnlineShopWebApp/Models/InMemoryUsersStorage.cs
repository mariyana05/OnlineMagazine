namespace OnlineShopWebApp.Models
{
    public class InMemoryUsersStorage : IUsersStorage
    {
        private List<User> _users = 
            [
            new User(1, "Name1", "Address", "PhoneNumber"),
            ];

        public void Add(User user) 
        {  
            _users.Add(user); 
        }
    }
}
