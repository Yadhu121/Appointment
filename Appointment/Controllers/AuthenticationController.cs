using Appointment.Models;
using Microsoft.AspNetCore.Mvc;

namespace Appointment.Controllers
{
    public class AuthenticationController : Controller
    {
        private readonly UserRegister _userRegister;
        private readonly UserLogin _userLogin;

        public AuthenticationController(UserRegister userRegister, UserLogin userLogin)
        {
            _userRegister = userRegister;
            _userLogin = userLogin;
        }

        [HttpGet]
        public IActionResult Registration()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Registration(RegistrationModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            int status = _userRegister.RegisterUser(model);

            if (status == 1)
            {
                TempData["Message"] = "Registration successful.";
                return View();
            }
            else if (status == -1)
            {
                TempData["Message"] = "Email already exists.";
            }
            else if (status == -2)
            {
                TempData["Message"] = "Phone number already exists";
            }
            else
            {
                TempData["Message"] = "Something went wrong. Try again.";
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = _userLogin.Login(model);

            if (result.status == -1)
            {
                ModelState.AddModelError("", "User not found");
                return View(model);
            }

            if (result.status == -2)
            {
                ModelState.AddModelError("", "Invalid password");
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", result.UserId);
            HttpContext.Session.SetString("UserName", result.FullName!);

            TempData["Success"] = "Login successful";

            return View();
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
