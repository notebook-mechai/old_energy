using AfaEnergyDashboard.Application.User;

using AfaEnergyDashboard.Application.User.ViewModels;

using Microsoft.AspNetCore.Identity;

using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace AfaEnergyDashboard.Controllers

{

    public class AccountController : Controller

    {


        private readonly SignInManager<Domain.IdentityList.User> _signInManager;

        private readonly ILogger<AccountController> _logger;

        private readonly IUserService _userService;
        public AccountController(ILogger<AccountController> logger, SignInManager<Domain.IdentityList.User> signInManager, IConfiguration configuration, IUserService userService)

        {
            _userService = userService;

            _signInManager = signInManager;


            _logger = logger;

        }

        public async Task<IActionResult> Login(string returnUrl = null)

        {

            if (_signInManager.IsSignedIn(User))

            {

                var signInUserId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

                var user = await _userService.FindUserById(new FindUserByIdQuery { Id = signInUserId });

                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

            }

            var model = new LoginViewModel()

            {

                ReturnUrl = returnUrl,

            };

            ViewData["returnUrl"] = returnUrl;

            return View(model);

        }

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)

        {

            try

            {

                if (_signInManager.IsSignedIn(User))

                {

                    var signInUserId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

                    var userModel = await _userService.FindUserById(new FindUserByIdQuery { Id = signInUserId });

                    return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

                }

                model.ReturnUrl = returnUrl;

                ViewData["returnUrl"] = returnUrl;

                string userId = "";

                var user = await _userService.FindUserByUserName(new FindUserByUserNameQuery { UserName = model.UserName });

                if (user?.UserResult == null || string.IsNullOrEmpty(user.UserResult.Id))
                {
                    ViewBag.ErrorMessage = "چنین کاربری موجود نمی باشد";
                    return View(model);
                }

                if (user.UserResult.IsDeleted)

                {

                    ViewBag.ErrorMessage = "چنین کاربری موجود نمی باشد";

                    return View(model);

                }

                else if (user.UserResult.IsEnable == false)

                {

                    ViewBag.ErrorMessage = "حساب کاربری شماغیرفعال است";

                    return View(model);

                }

                else

                {

                    var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, true);

                    if (result.Succeeded)

                    {

                        userId = user.UserResult.Id;

                        HttpContext.Response.Cookies.Append("UserRole", "کاربر سیستم", new Microsoft.AspNetCore.Http.CookieOptions { Path = "/", HttpOnly = true, });

                        _logger.LogInformation("User Login {UserInfo}", model);

                        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))

                            return Redirect(returnUrl);

                        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

                    }

                    else

                    {

                        if (user.UserResult != null)

                        {

                            await _userService.IncreaseUnSuccessfulLogin(new IncreaseUnSuccessfulLoginCommand { Id = user.UserResult.Id });

                        }

                    }

                    if (result.IsLockedOut)

                    {

                        ViewBag.ErrorMessage = "حساب کاربری شما به دلیل ورود ناموفق به مدت پنج دقیقه قفل شده است";

                        return View(model);

                    }

                    ViewBag.ErrorMessage = "رمزعبور یا نام کاربری اشتباه است";

                    _logger.LogInformation("User Login Failed {UserInfo}", model);

                }

                return View(model);

            }

            catch (System.Exception ex)

            {

                _logger.LogError("error" + ex.Message);

                return View(model);

            }

        }

        public async Task<IActionResult> LogOut()

        {

            _logger.LogInformation("User Logout");

            foreach (var cookie in Request.Cookies.Keys)

            {

                Response.Cookies.Delete(cookie);

            }

            var user = User as ClaimsPrincipal;

            var identity = user.Identity as ClaimsIdentity;

            var claim = (from c in user.Claims select c).ToList();

            foreach (var c in claim)

            {

                identity.RemoveClaim(c);

            }

            await _signInManager.SignOutAsync();

            return RedirectToAction("Login", "Account");

        }

    }

}
