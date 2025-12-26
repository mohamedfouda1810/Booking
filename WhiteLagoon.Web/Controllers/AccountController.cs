using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WhiteLagoon.Application.Common.Interfaces;
using WhiteLagoon.Application.Common.Utility;
using WhiteLagoon.Domain.Entities;
using WhiteLagoon.Web.ViewModels;

namespace WhiteLagoon.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUnitOfWork _repo;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signinManager;
        private RoleManager<IdentityRole> _roleManager;
        public AccountController(IUnitOfWork repo,
            SignInManager<ApplicationUser> signinManager,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _repo = repo;
            _signinManager = signinManager;
            _userManager = userManager;
            _roleManager = roleManager;

        }


        public IActionResult Login(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            LoginVM loginvm = new()
            {
                RedirectUrl = returnUrl
            };
            return View(loginvm);
        }
        public async Task<IActionResult> Register(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            if (!_roleManager.RoleExistsAsync(SD.Role_Admin).GetAwaiter().GetResult())
            {
                await _roleManager.CreateAsync(new IdentityRole(SD.Role_Admin));
                await _roleManager.CreateAsync(new IdentityRole(SD.Role_Customer));

            }
            RegisterVM registervm = new()
            {
                RoleList = _roleManager.Roles.Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Text = x.Name,
                    Value = x.Name
                }),
                RedirectUrl = returnUrl

            };
            return View(registervm);
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM obj)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser user = new()
                {
                    Name = obj.Name,
                    Email = obj.Email,
                    PhoneNumber = obj.PhoneNumber,
                    NormalizedEmail = obj.Email.ToUpper(),
                    EmailConfirmed = true,
                    UserName = obj.Email,
                    CreatedAt = DateTime.Now,
                };
                var result = await _userManager.CreateAsync(user, obj.Password);

                if (result.Succeeded)
                {

                    if (!string.IsNullOrEmpty(obj.Role))
                    {
                        await _userManager.AddToRoleAsync(user, obj.Role);

                    }
                    else
                    {
                        await _userManager.AddToRoleAsync(user, SD.Role_Customer);
                    }
                    await _signinManager.SignInAsync(user, isPersistent: false);


                    if (string.IsNullOrEmpty(obj.RedirectUrl))
                    {
                        return RedirectToAction("Index", "Home");

                    }
                    else
                    {
                        return LocalRedirect(obj.RedirectUrl);

                    }

                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);

                }
            }
            obj.RoleList = _roleManager.Roles.Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Text = x.Name,
                Value = x.Name
            });

            return View(obj);
        }

        [HttpPost]
        public async Task<IActionResult> login(LoginVM obj)
        {
            if (ModelState.IsValid)
            {
                var result = await _signinManager
                    .PasswordSignInAsync(obj.Email, obj.Password, obj.RememberMe, lockoutOnFailure: false);
                if (result.Succeeded)
                {

                    if (string.IsNullOrEmpty(obj.RedirectUrl))
                    {
                        return RedirectToAction("Index", "Home");

                    }
                    else
                    {
                        return LocalRedirect(obj.RedirectUrl);

                    }

                }
                else
                {
                    ModelState.AddModelError("", "Invalid Login attempt");
                }

            }



            return View(obj);



        }
        public async Task<IActionResult> LogoutAsync()
        {
            await _signinManager.SignOutAsync();
            return RedirectToAction("Index", "Home");

        }
        public IActionResult AccessDenied()
        {
            return View();  
        }
    }
}
