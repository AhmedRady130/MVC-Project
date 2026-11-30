using Demo.DataAccess.Model.IdentityModel;
using Demo.Presention.Utilities;
using Demo.Presention.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presention.Controllers
{
    public class AccountController(UserManager<ApplicationUser> _userManager,SignInManager<ApplicationUser> _signInManager) : Controller
    {
        //Regiseter-Login-Logout-Forgot-resert-sendlink
        #region Register
        [HttpGet]
        //[Authorize()]
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(RegisterViewModel viewModel)
        {
            if (!ModelState.IsValid) return View(viewModel);
            var User = new ApplicationUser()
            {
                FirstName = viewModel.FirstName,
                LastName = viewModel.LastName,
                Email = viewModel.Email,
                UserName = viewModel.UserName,
            };
            var Result = _userManager.CreateAsync(User, viewModel.Password).Result;  //validate lower,uppeer,special
            if (Result.Succeeded) return RedirectToAction("Login");
            else
            {
                foreach (var error in Result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(viewModel);
            }
        }
        #endregion
        #region Login
        [HttpGet] 
        public IActionResult Login()=> View();
        [HttpPost]
        public IActionResult Login (LoginViewModel viewModel)
        {
            if (!ModelState.IsValid) return View(viewModel);
           var User= _userManager.FindByEmailAsync(viewModel.Email).Result;
            if(User != null)
            {
                bool Flag = _userManager.CheckPasswordAsync(User, viewModel.Password).Result;
                if (Flag) {
                 var Result=   _signInManager.PasswordSignInAsync(User, viewModel.Password, viewModel.RememberMe, false).Result;
                    if (Result.IsNotAllowed) ModelState.AddModelError(string.Empty, "not allowed");
                    if (Result.IsLockedOut) ModelState.AddModelError(string.Empty, "locked out");
                    if (Result.Succeeded) return RedirectToAction(nameof(HomeController.Privacy), "Home");

                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid Login");
            }
            return View(viewModel);
        }
        #endregion
        #region Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            _signInManager.SignOutAsync().Wait();
            return RedirectToAction(nameof(Login));
        }
        #endregion
        #region Forgot Pass 
        [HttpGet]
        public IActionResult ForgetPassword() => View();
        [HttpPost]
        [HttpPost]
        public IActionResult SendResetPasswordLink(ForgetPasswordViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var User = _userManager.FindByEmailAsync(viewModel.Email).Result;
                if (User != null)
                {
                    ////Base/Account/ResetPassword?email=arady
                    var Token = _userManager.GeneratePasswordResetTokenAsync(User).Result;
                    var ResetPasswordLink = Url.Action("ResetPassword", "Account", new { Email = viewModel.Email, Token }, Request.Scheme);
                    //send email
                    var email = new Email()
                    {
                        To = viewModel.Email,
                        Subject = "Reset Password",
                        Body = ResetPasswordLink
                    };
                    //need mail server
                    EmailSeeting.SendEmail(email);
                    return RedirectToAction(nameof(CheckYourInbox));
                }
            }
            ModelState.AddModelError(string.Empty, "Invalid");
            return View(nameof(ForgetPassword), viewModel);
        }
        [HttpGet]
        public IActionResult CheckYourInbox()=>View();
        [HttpGet]
        public IActionResult ResetPassword(string email,string Token)
        {
            TempData["email"]=email;
            TempData["token"]=Token;
            return View();
        }
        [HttpPost]
        public IActionResult ResetPassword(ResetPasswordViewModel viewModel)
        {
            if (!ModelState.IsValid) return View(viewModel);
            //email-token-newwpass
            string email = TempData["email"] as string ?? "";
            string Token = TempData["Token"] as string ?? "";
            var User = _userManager.FindByEmailAsync(email).Result;
            if (User != null)
            {
                var Result = _userManager.ResetPasswordAsync(User, Token, viewModel.Password).Result;
                if (Result.Succeeded) return RedirectToAction(nameof(Login));
                else
                {
                    foreach (var error in Result.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(nameof(ResetPassword), viewModel);

        }
        #endregion
    }
}
