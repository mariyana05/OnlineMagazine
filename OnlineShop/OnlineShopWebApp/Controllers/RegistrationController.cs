using Microsoft.AspNetCore.Mvc;
using OnlineShopWebApp.Areas.Admin.Models;
using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;

namespace OnlineShopWebApp.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly IUsersStorage _usersStorage;
        private readonly IRolesStorage _rolesStorage;

       public RegistrationController(IUsersStorage usersStorage, IRolesStorage rolesStorage)
        {
            _usersStorage = usersStorage;    
            _rolesStorage = rolesStorage;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Registration(Registration registration)
        {
            if (registration.Login == registration.Password)
            {
                ModelState.AddModelError("", "Имя и пароль не должны совпадать");
                return View("Index");
            }
            var userExist = _usersStorage.GetByName(registration.Login);
            if (userExist != null)
            {
                ModelState.AddModelError("", "Пользователь с таким именем уже существует");
                return View("Index");
            }
            if (ModelState.IsValid)
            {      
               
                var newUserAccount = new UserAccount()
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
                _usersStorage.Add(newUserAccount);
            }
            return RedirectToAction(nameof(Index), "Home");
        }
    }
}
