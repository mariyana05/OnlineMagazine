
namespace OnlineShopWebApp.Models
{
    public class UserAccount
    {
        public Guid Id { get; set; }
        public string Login { get; set; }
        public string SurName {  get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public string Phone { get; set; }       

    }
}