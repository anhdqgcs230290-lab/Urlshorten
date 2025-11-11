using ELibrary.MVC.Data.Entities.Identities;
using ELibrary.MVC.ViewModels.Identities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;
using System.Text.Encodings.Web;

namespace ELibrary.MVC.Controllers
{
    public class AuthenticationController : Controller
    {
        private readonly SignInManager<ELibraryUser> _signInManager;
        private readonly UserManager<ELibraryUser> _userManager;
        private readonly IUserStore<ELibraryUser> _userStore;
        private readonly IUserEmailStore<ELibraryUser> _emailStore;

        public AuthenticationController(SignInManager<ELibraryUser> signInManager,
            UserManager<ELibraryUser> userManager,
            IUserStore<ELibraryUser> userStore)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _userStore = userStore;
            _emailStore = GetEmailStore();
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Login(string? returnUrl = null)
        {
            var errorMessage = TempData["ErrorMessage"] as string;
            if (!string.IsNullOrEmpty(errorMessage))
            {
                ModelState.AddModelError(string.Empty, errorMessage);
            }

            returnUrl ??= Url.Content("~/");

            // Clear the existing external cookie to ensure a clean login process
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            var loginVM = new LoginVM
            {
                ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList(),
                ReturnUrl = returnUrl
            };

            return View(loginVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM loginVM)
        {
            loginVM.ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(loginVM.Email);
                if(user != null)
                {
                    var isEmailConfirmed = await _userManager.IsEmailConfirmedAsync(user);
                    if(!isEmailConfirmed)
                    {
                        return RedirectToAction(nameof(RegisterConfirmation), new 
                        { 
                            email = loginVM.Email, 
                            returnUrl = loginVM.ReturnUrl 
                        });
                    }
                }
                // This doesn't count login failures towards account lockout
                // To enable password failures to trigger account lockout, set lockoutOnFailure: true
                var result = await _signInManager.PasswordSignInAsync(loginVM.Email, loginVM.Password, loginVM.RememberMe, lockoutOnFailure: false);
                if (result.Succeeded)
                {
                    //_logger.LogInformation("User logged in.");
                    return LocalRedirect(loginVM.ReturnUrl);
                }
                if (result.RequiresTwoFactor)
                {
                    return RedirectToAction("LoginWith2fa", new { ReturnUrl = loginVM.ReturnUrl, RememberMe = loginVM.RememberMe });
                }
                if (result.IsLockedOut)
                {
                    //_logger.LogWarning("User account locked out.");
                    return RedirectToAction("Lockout");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return View(loginVM);
                }
            }
            TempData["ErrorMessage"] = "Unsuccessful Login!";
            return View(loginVM);
        }

        public async Task<IActionResult> Register(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            var registerVM = new RegisterVM
            {
                ReturnUrl = returnUrl,
                ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList(),
            };
            
            return View(registerVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterVM registerVM)
        {
            registerVM.ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            if (ModelState.IsValid)
            {
                var user = CreateUser();
                //var user = new ELibraryUser { };

                await _userStore.SetUserNameAsync(user, registerVM.Email, CancellationToken.None);
                await _emailStore.SetEmailAsync(user, registerVM.Email, CancellationToken.None);
                var result = await _userManager.CreateAsync(user, registerVM.Password);

                if (result.Succeeded)
                {
                    //_logger.LogInformation("User created a new account with password.");

                    var userId = await _userManager.GetUserIdAsync(user);
                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                    var callbackUrl = Url.Page(
                        "/Account/ConfirmEmail",
                        pageHandler: null,
                        values: new { area = "Identity", userId = userId, code = code, returnUrl = registerVM.ReturnUrl },
                        protocol: Request.Scheme);

                    //await _emailSender.SendEmailAsync(registerVM.Email, "Confirm your email",
                    //    $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

                    if (_userManager.Options.SignIn.RequireConfirmedAccount)
                    {
                        return RedirectToAction("RegisterConfirmation", new { email = registerVM.Email, returnUrl = registerVM.ReturnUrl });
                    }
                    else
                    {
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        return LocalRedirect(registerVM.ReturnUrl);
                    }
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(registerVM);
        }

        public async Task<IActionResult> RegisterConfirmation(string email, string? returnUrl = null)
        {
            if (email == null)
            {
                return RedirectToPage("/Index");
            }
            returnUrl = returnUrl ?? Url.Content("~/");

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return NotFound($"Unable to load user with email '{email}'.");
            }
            var userId = await _userManager.GetUserIdAsync(user);
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var registerConfirmationVM = new RegisterConfirmationVM
            {
                Email = email,
                // Once you add a real email sender, you should remove this code that lets you confirm the account
                DisplayConfirmAccountLink = true,
                UserId = userId,
                Code = code,
            };
            
            if (registerConfirmationVM.DisplayConfirmAccountLink)
            {
                registerConfirmationVM.EmailConfirmationUrl = Url.Action("RegisterConfirmation", "Authentication", 
                    new RegisterConfirmationVM
                    {
                        Email = email,
                        DisplayConfirmAccountLink = true,
                        ReturnUrl = returnUrl,
                        UserId = userId,
                        Code = code,
                        EmailConfirmationUrl = ""
                    });
            }
            return View(registerConfirmationVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterConfirmation(RegisterConfirmationVM registerConfirmationVM)
        {
            if (ModelState.IsValid)
            {
                if (registerConfirmationVM.UserId == null || registerConfirmationVM.Code == null)
                {
                    return RedirectToAction(nameof(Login));
                }

                var user = await _userManager.FindByIdAsync(registerConfirmationVM.UserId);
                if (user == null)
                {
                    return NotFound($"Unable to load user with ID '{registerConfirmationVM.UserId}'.");
                }

                var code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(registerConfirmationVM.Code));
                var result = await _userManager.ConfirmEmailAsync(user, code);
                TempData["StatusMessage"] = result.Succeeded ? "Thank you for confirming your email." : "Error confirming your email.";
                return LocalRedirect(registerConfirmationVM.ReturnUrl);
            }
            return View(registerConfirmationVM);
        }

        #region Khối Private Methods
        private ELibraryUser CreateUser()
        {
            try
            {
                return Activator.CreateInstance<ELibraryUser>();
            }
            catch
            {
                throw new InvalidOperationException($"Can't create an instance of '{nameof(ELibraryUser)}'. " +
                    $"Ensure that '{nameof(ELibraryUser)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                    $"override the register page in /Areas/Identity/Pages/Account/Register.cshtml");
            }
        }

        private IUserEmailStore<ELibraryUser> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("The default UI requires a user store with email support.");
            }
            return (IUserEmailStore<ELibraryUser>)_userStore;
        }
        #endregion



    }
}
