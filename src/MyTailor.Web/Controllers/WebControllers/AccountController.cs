using System.Linq;
using System.Threading.Tasks;
using MyTailor.Web.ViewModels.AccountViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using MyTailor.Web;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using AspNet.Security.OpenIdConnect.Primitives;
using MyTailor.Web.Identity;
using MyTailor.Web.Filters;
using MyTailor.Core.CommonEnums;
using System;
using MyTailor.Core.RepositoryInterfaces;
using entity = MyTailor.Core.Entities;
using MyTailor.Core.AppSettings;
using Microsoft.AspNetCore.Http;
//using AspNetCoreSpa.Web.Filters;
//using AspNetCoreSpa.Core.Entities;
//using AspNetCoreSpa.Core.ViewModels.AccountViewModels;


namespace MyTailor.Web.Controllers.WebControllers
{
    [Authorize]
    [Route("api/[controller]")]
    public class AccountController : BaseWebController
    {
        private readonly IOptions<IdentityOptions> _identityOptions;
        private readonly UserManager<MyTailorIdentityUser> _userManager;
        private readonly SignInManager<MyTailorIdentityUser> _signInManager;
        private readonly IEmailSender _emailSender;
        private readonly ILogger _logger;
        private IOptions<AppSettings> _settings;
        private readonly ITailorBusinessInfoRepository _tailorBusinessInfoRepository;
        private readonly IUserExtraInfoRepository _userExtraInfoRepository;
        public AccountController(
            UserManager<MyTailorIdentityUser> userManager,
            IOptions<IdentityOptions> identityOptions,
            SignInManager<MyTailorIdentityUser> signInManager,
            IEmailSender emailSender,
            ILoggerFactory loggerFactory,
            IUserExtraInfoRepository userExtraInfoRepository,
            ITailorBusinessInfoRepository tailorBusinessInfoRepository,
             IOptions<AppSettings> settings)
        {
            _userManager = userManager;
            _identityOptions = identityOptions;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _logger = loggerFactory.CreateLogger<AccountController>();
            _userExtraInfoRepository = userExtraInfoRepository;
            _tailorBusinessInfoRepository = tailorBusinessInfoRepository;
            this._settings = settings;
        }


        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody]LoginViewModel model)
        {
            // This doesn't count login failures towards account lockout
            // To enable password failures to trigger account lockout, set lockoutOnFailure: true
            var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
            if (result.Succeeded)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                var roles = await _userManager.GetRolesAsync(user);
                _logger.LogInformation(1, "User logged in.");
                return AppUtils.SignIn(user, roles);
            }
            if (result.RequiresTwoFactor)
            {
                return RedirectToAction(nameof(SendCode), new { RememberMe = model.RememberMe });
            }
            if (result.IsLockedOut)
            {
                _logger.LogWarning(2, "User account locked out.");
                return BadRequest(new ApiError("Lockout"));
            }
            else
            {
                return BadRequest(new ApiError("Invalid login attempt."));
            }

        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody]RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var currentUser = new MyTailorIdentityUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.Firstname,
                    LastName = model.Lastname,
                    Mobile = model.Mobile,
                    CreatedDate = DateTime.UtcNow,
                    LastLoginDateTime = DateTime.UtcNow,
                    CountryId = model.CountryId,
                };
                IdentityResult roleAddResult = null;
                string userRole = "";
                if (model.UserType == (int)UserTypes.Tailor)
                {
                    userRole = "Tailor";
                    currentUser.ExpiryDateTime = DateTime.UtcNow.AddMonths(1);
                }
                else if (model.UserType == (int)UserTypes.Tailorworker)
                {
                    userRole = "Tailorworker";
                    currentUser.ExpiryDateTime = DateTime.UtcNow.AddMonths(1);
                }
                else
                {
                    //All users will get same exipre date time 
                    //user never expire 
                    userRole = "User";
                    currentUser.ExpiryDateTime = Convert.ToDateTime("2018-07-19").AddYears(100);
                }
                var result = await _userManager.CreateAsync(currentUser, model.Password);
                if (result.Succeeded)
                {
                    // Add custom claim
                    // ASP.NET Identity does not remember claim value types. So, if it was important that the office claim be an integer(rather than a string)
                    //var officeClaim = new Claim(OpenIdConnectConstants.Claims.PhoneNumber, currentUser.Mobile.ToString(), ClaimValueTypes.Integer);
                    //await _userManager.AddClaimAsync(currentUser, officeClaim);
                    roleAddResult = await _userManager.AddToRoleAsync(currentUser, userRole);
                    if (roleAddResult != null && roleAddResult.Succeeded)
                    {
                        if (userRole == "Tailor")
                        {
                            InsertTailorExtraInfo(currentUser);
                        }
                        else if (userRole == "User")
                        {
                            InsertUserExtraInfo(currentUser);
                        }

                        //Welcome email 
                        await _emailSender.SendWelcomeEmail(model.Email, model.Firstname);

                        //Add user to 
                        //var code = await _userManager.GenerateEmailConfirmationTokenAsync(currentUser);
                        //var host = Request.Scheme + "://" + Request.Host;
                        //var callbackUrl = host + "?userId=" + currentUser.Id + "&emailConfirmCode=" + code;
                        //var confirmationLink = "<a class='btn-primary' href=\"" + callbackUrl + "\">Confirm email address</a>";
                        //_logger.LogInformation(3, "User created a new account with password.");
                        //await _emailSender.SendEmailAsync(model.Email, "Registration confirmation email", confirmationLink);
                        return NoContent();
                    }
                }
                AddErrors(result);
            }
            // If we got this far, something failed, redisplay form
            return BadRequest(new ApiError(ModelState));
        }


        [HttpGet("ConfirmEmail")]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmEmail(string userId, string code)
        {
            if (userId == null || code == null)
            {
                return View("Error");
            }
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return View("Error");
            }
            var result = await _userManager.ConfirmEmailAsync(user, code);
            return View(result.Succeeded ? "ConfirmEmail" : "Error");
        }

        /*User will get email for reset password and. this will be from andriod */
        [HttpPost("ForgotPassword")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword([FromBody]ForgotPasswordViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    if (model.ClientId != _settings.Value.AppClient.ClientId || model.ClientSecret != _settings.Value.AppClient.ClientSecret)
                    {
                        return StatusCode(StatusCodes.Status400BadRequest, "invalid ClientId or ClientSecret");
                    }

                    var currentUser = await _userManager.FindByNameAsync(model.Email);
                    if (currentUser == null) //|| !(await _userManager.IsEmailConfirmedAsync(currentUser)))
                    {
                        // Don't reveal that the user does not exist or is not confirmed
                        return StatusCode(StatusCodes.Status200OK, "Please check your email to reset your password");
                    }
                    var code = await _userManager.GeneratePasswordResetTokenAsync(currentUser);
                    var callbackUrl = Url.Action("ResetPassword", "Account", new { userId = currentUser.Id, code = code }, protocol: HttpContext.Request.Scheme);
                    var fullName = currentUser.FirstName;
                    await _emailSender.SendResetPasswordEmail(model.Email, fullName, callbackUrl);
                    return StatusCode(StatusCodes.Status200OK, "Please check your email to reset your password");
                    // For more information on how to enable account confirmation and password reset please visit https://go.microsoft.com/fwlink/?LinkID=532713
                    // Send an email with this link
                    //var code = await _userManager.GeneratePasswordResetTokenAsync(currentUser);

                    //var host = Request.Scheme + "://" + Request.Host;
                    //var callbackUrl = host + "?userId=" + currentUser.Id + "&passwordResetCode=" + code;
                    //var confirmationLink = "<a class='btn-primary' href=\"" + callbackUrl + "\">Reset your password</a>";
                    //await _emailSender.SendEmailAsync(model.Email, "Forgotten password email", confirmationLink);
                    //return NoContent(); // sends 204
                }
                return StatusCode(StatusCodes.Status400BadRequest, ModelState.Values.SelectMany(x => x.Errors));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
            }
        }

        /*Reset password only from web  */
        /*from app user enter email and user will get email to reset password and after email user set from web  */

        /// <summary>
        /// Reset password, only for web
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [HttpGet("~/Account/ResetPassword")]
        [AllowAnonymous]
        public IActionResult ResetPassword(string code = null)
        {
            return code == null ? View("Error") : View();
        }

        [HttpPost("~/Account/ResetPassword")]
        [AllowAnonymous]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = await _userManager.FindByNameAsync(model.Email);
            if (user == null)
            {
                // Don't reveal that the user does not exist
                return RedirectToAction(nameof(AccountController.ResetPasswordConfirmation), "Account");
            }
            var result = await _userManager.ResetPasswordAsync(user, model.Code, model.Password);
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(AccountController.ResetPasswordConfirmation), "Account");
            }
            AddErrors(result);
            return View();
        }

        /// <summary>
        /// only for web. display confirmations message
        /// </summary>
        /// <returns></returns>
        [HttpGet("~/Account/ResetPasswordConfirmation")]
        [AllowAnonymous]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }
        /* 
       [HttpPost("resetpassword")]
       [AllowAnonymous]
       public async Task<IActionResult> ResetPassword([FromBody]ResetPasswordViewModel model)
       {
           var user = await _userManager.FindByNameAsync(model.Email);

           if (user == null)
           {
               // Don't reveal that the user does not exist
               return Ok("Reset confirmed");
           }
           var result = await _userManager.ResetPasswordAsync(user, model.Code, model.Password);
           if (result.Succeeded)
           {
               return Ok("Reset confirmed"); ;
           }
           AddErrors(result);
           return BadRequest(new ApiError(ModelState));
       }
       */
        [HttpGet("SendCode")]
        [AllowAnonymous]
        public async Task<ActionResult> SendCode(string returnUrl = null, bool rememberMe = false)
        {
            var user = await _signInManager.GetTwoFactorAuthenticationUserAsync();
            if (user == null)
            {
                return BadRequest(new ApiError("Error"));
            }
            var userFactors = await _userManager.GetValidTwoFactorProvidersAsync(user);
            var factorOptions = userFactors.Select(purpose => new SelectListItem { Text = purpose, Value = purpose }).ToList();
            return View(new SendCodeViewModel { Providers = factorOptions, ReturnUrl = returnUrl, RememberMe = rememberMe });
        }

        [HttpPost("SendCode")]
        [AllowAnonymous]
        public async Task<IActionResult> SendCode([FromBody]SendCodeViewModel model)
        {
            var user = await _signInManager.GetTwoFactorAuthenticationUserAsync();
            if (user == null)
            {
                return BadRequest(new ApiError("Error"));
            }

            // Generate the token and send it
            var code = await _userManager.GenerateTwoFactorTokenAsync(user, model.SelectedProvider);
            if (string.IsNullOrWhiteSpace(code))
            {
                return BadRequest(new ApiError("Error"));
            }

            var message = "Your security code is: " + code;
            if (model.SelectedProvider == "Email")
            {
                await _emailSender.SendEmailAsync(user.Email, "Security Code", message);
            }
            // else if (model.SelectedProvider == "Phone")
            // {
            //     await _smsSender.SendSmsAsync(await _userManager.GetPhoneNumberAsync(user), message);
            // }

            return RedirectToAction(nameof(VerifyCode), new { Provider = model.SelectedProvider, ReturnUrl = model.ReturnUrl, RememberMe = model.RememberMe });
        }

        [HttpGet("VerifyCode")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyCode(string provider, bool rememberMe, string returnUrl = null)
        {
            // Require that the user has already logged in via username/password or external login
            var user = await _signInManager.GetTwoFactorAuthenticationUserAsync();
            if (user == null)
            {
                return BadRequest(new ApiError("Error"));
            }
            return View(new VerifyCodeViewModel { Provider = provider, ReturnUrl = returnUrl, RememberMe = rememberMe });
        }


        [HttpPost("VerifyCode")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyCode(VerifyCodeViewModel model)
        {
            // The following code protects for brute force attacks against the two factor codes.
            // If a user enters incorrect codes for a specified amount of time then the user account
            // will be locked out for a specified amount of time.
            var result = await _signInManager.TwoFactorSignInAsync(model.Provider, model.Code, model.RememberMe, model.RememberBrowser);
            if (result.Succeeded)
            {
                // return RedirectToLocal(model.ReturnUrl);
            }
            if (result.IsLockedOut)
            {
                _logger.LogWarning(7, "User account locked out.");
                return View("Lockout");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid code.");
                return View(model);
            }
        }

        [HttpPost("logout")]
        public async Task<IActionResult> LogOff()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation(4, "User logged out.");
            return NoContent();
        }

        #region Helpers

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        private Task<MyTailorIdentityUser> GetCurrentUserAsync()
        {
            return _userManager.GetUserAsync(HttpContext.User);
        }

        private int InsertUserExtraInfo(MyTailorIdentityUser user)
        {
            var userExtraInfo = new entity.UserExtraInfoEntity
            {
                IdentityUserId = user.Id,
                PhoneNumber2 = user.Mobile,
                CountryId = user.CountryId,
            };
            return _userExtraInfoRepository.InsertAsync(userExtraInfo).Result.Value;
        }
        private int InsertTailorExtraInfo(MyTailorIdentityUser user)
        {
            var tailorBusinessInfo = new entity.TailorBusinessInfoEntity
            {
                IdentityUserId = user.Id,
                CountryId = user.CountryId
            };
            return _tailorBusinessInfoRepository.InsertAsync(tailorBusinessInfo).Result.Value;
        }
        #endregion
    }
}
