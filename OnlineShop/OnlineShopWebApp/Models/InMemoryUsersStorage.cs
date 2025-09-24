namespace OnlineShopWebApp.Models
{
    public class InMemoryUsersStorage : IUsersStorage
    {
        private List<User> _users = 
            [
            new User("User1", "Name1", "Address1", "PhoneNumber1")
            ];

        public void Add(User user) 
        {  
            _users.Add(user); 
        }

    }
}
