using System.Linq;
using System.Threading.Tasks;
using MyTailor.Web.ViewModels.ManageViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using System.IO;
using System;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Encodings.Web;
using MyTailor.Web;
using MyTailor.Web.Identity;
using MyTailor.Web.Filters;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using System.Threading;
using OpenIddict.Core;
using OpenIddict.EntityFrameworkCore.Models;
using OpenIddict.Abstractions;
using MyTailor.Core.AppSettings;
using Microsoft.Extensions.Options;
using MyTailor.Web.ApiModels;
using MyTailor.Web.Extensions;
using MyTailor.Core.RepositoryInterfaces;
using Microsoft.AspNetCore.Hosting;
using System.Net.Http.Headers;
using System.Collections.Generic;

using entity = MyTailor.Core.Entities;
namespace MyTailor.Web.Controllers.ApiControllers
{
    [Route("api/[controller]")]
    public class AccountManagerController : BaseApiController
    {
        private readonly MyTailorIdentityContext _context;
        private readonly UserManager<MyTailorIdentityUser> _userManager;
        private readonly SignInManager<MyTailorIdentityUser> _signInManager;
        private readonly IEmailSender _emailSender;
        private readonly ILogger _logger;
        private readonly UrlEncoder _urlEncoder;
        private const string AuthenicatorUriFormat = "otpauth://totp/{0}:{1}?secret={2}&issuer={0}&digits=6";
        private readonly IAccountManager _accountManager;
        private readonly IMapper _mapper;
        private readonly IOptions<AppSettings> _appSettings;
        private readonly IUserExtraInfoRepository _userExtraInfoRepository;

        private readonly IHostingEnvironment _env;
        //private readonly string UploadBaseUrl;

        private readonly ITailorBusinessInfoRepository _tailorBusinessInfoRepository;
        IServiceScopeFactory _scopeFactory;


        public AccountManagerController(
        MyTailorIdentityContext context,
        UserManager<MyTailorIdentityUser> userManager,
        SignInManager<MyTailorIdentityUser> signInManager,
        IEmailSender emailSender,
        ILoggerFactory loggerFactory,
        UrlEncoder urlEncoder,
        IAccountManager accountManager,
        IMapper mapper,
        IOptions<AppSettings> appSettings,
        IUserExtraInfoRepository userExtraInfoRepository,
        IHostingEnvironment env,
         ITailorBusinessInfoRepository tailorBusinessInfoRepository,
        IServiceScopeFactory scopeFactory)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _logger = loggerFactory.CreateLogger<AccountManagerController>();
            _urlEncoder = urlEncoder;
            _accountManager = accountManager;
            this._mapper = mapper;
            _appSettings = appSettings;
            _scopeFactory = scopeFactory;
            _userExtraInfoRepository = userExtraInfoRepository;

            this._env = env;

            //this.UploadBaseUrl = "content/profile";
            _tailorBusinessInfoRepository = tailorBusinessInfoRepository;
        }

        /*
         * //setup the configuration in db and create the roles 
         await CreateRoles();                    
        using (var scope = _scopeFactory.CreateScope())
        {
            AddOpenIdConnectOptions(scope, CancellationToken.None).GetAwaiter().GetResult();
        }
        *//* 
          return _userManager.GetUserAsync(HttpContext.User);
         */

        //return Ok(new IndexViewModel
        //{
        //    FirstName = user.FirstName,
        //    LastName = user.LastName,
        //    Username = user.UserName,
        //    IsEmailConfirmed = user.EmailConfirmed,
        //    Email = user.Email,
        //    PhoneNumber = user.PhoneNumber
        //});

        /// <summary>
        /// Get current user info
        /// </summary>
        /// <returns></returns>
        [HttpGet("userinfo")]
        public async Task<IActionResult> UserInfo()
        {
            /*
             * //setup the configuration in db and create the roles 
             await CreateRoles();                    
            using (var scope = _scopeFactory.CreateScope())
            {
                AddOpenIdConnectOptions(scope, CancellationToken.None).GetAwaiter().GetResult();
            }
            */
            var user = await GetCurrentUserAsync();
            if (user == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, "current user is null");
            }
            var currentUserInfo = new CurrentUserInfoViewModel
            {
                CurrentUserFirstName = user.FirstName,
                CurrentUserLastName = user.LastName,
                CurrentUserUsername = user.UserName,
                CurrentUserEmail = user.Email,
                CurrentUserPhoneNumber1 = user.PhoneNumber,
                CurrentUserPhoneNumber2 = "",
                CurrentUserExpiryDateTime = user.ExpiryDateTime.ToString(),
                CurrentUserIsTailor = HttpContext.User.IsTailor(),
                CurrentUserIsTailorworker = HttpContext.User.IsTailorworker(),
                CurrentUserIsUser = HttpContext.User.IsUser(),
                CurrentUserIsAdmin = HttpContext.User.IsAdmin()
            };
            return new OkObjectResult(currentUserInfo);
        }

        /// <summary>
        /// update current user info
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("userinfo")]
        public async Task<IActionResult> UserInfo([FromBody]IndexViewModel model)
        {

            var user = await GetCurrentUserAsync();
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.UserName = string.IsNullOrEmpty(model.Username) ? user.UserName : model.Username;
            user.Email = string.IsNullOrEmpty(model.Email) ? user.Email : model.Email;
            user.PhoneNumber = model.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);
            if (result == IdentityResult.Success)
            {
                return Ok(new IndexViewModel
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Username = user.UserName,
                    IsEmailConfirmed = user.EmailConfirmed,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber
                });
            }

            return BadRequest(new ApiError("Unable to update user info"));
        }


        /// <summary>
        /// Change current user password 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("changepassword")]
        public async Task<IActionResult> ChangePassword([FromBody]ChangePasswordViewModel model)
        {
            var user = await GetCurrentUserAsync();
            var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
            if (result.Succeeded)
            {
                _logger.LogInformation(3, "User changed their password successfully.");
                return NoContent();
            }
            return BadRequest(new ApiError("Unable to change password"));
        }

        /// <summary>
        /// set current user password 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("setpassword")]
        public async Task<IActionResult> SetPassword([FromBody]SetPasswordViewModel model)
        {
            var user = await GetCurrentUserAsync();
            var result = await _userManager.AddPasswordAsync(user, model.NewPassword);
            if (result.Succeeded)
            {
                return NoContent();
            }
            return BadRequest(new ApiError("Unable to set password"));
        }

        /// <summary>
        /// User photo. not NotImplementedException
        /// </summary>
        /// <returns></returns>
        [HttpGet("photo")]
        public IActionResult UserPhoto()
        {
            //return url of profile picture 
            var userId = HttpContext.User.GetUserId();
            var uploadPath = Path.Combine(_env.ContentRootPath, "Uploads/profile", userId.ToString());
            System.IO.DirectoryInfo di = new DirectoryInfo(uploadPath);
            ProfilePictureViewModel model = new ProfilePictureViewModel();
            if (di.GetFiles()!= null && di.GetFiles().Count()> 0)
            {
                var fileInfo = di.GetFiles()[0];
                var uploadBaseUrl = "content/profile/"+ userId.ToString() + "/" + fileInfo.Name;
                var location = new Uri($"{Request.Scheme}://{Request.Host}");
                var apiBaseUrl = location.AbsoluteUri;
                model.AbsolutePictureUrl = string.Format("{0}{1}", apiBaseUrl, uploadBaseUrl);
                return Ok(model);
            }
            return Ok(model);
        }
        
        
        /// <summary>
        ///   throw new NotImplementedException();
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        //async Task<
        [HttpPost("photo")]
        public async Task<IActionResult> UserPhoto([FromForm]List<IFormFile> files)
        {
            try
            {
                if(Request.Form == null || Request.Form.Files[0]== null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "file is null");
                }
                var currentUser = await GetCurrentUserAsync();
                var file = Request.Form.Files[0];
                //var uploadFile = files.FirstOrDefault();
                if (currentUser != null && file != null && file.Length > 0)
                {
                    var uploadPath = Path.Combine(_env.ContentRootPath, "Uploads/profile");
                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }
                    //userid 
                    uploadPath = Path.Combine(uploadPath, currentUser.Id.ToString());
                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }
                    //delete if any previous
                    System.IO.DirectoryInfo di = new DirectoryInfo(uploadPath);
                    foreach (var fileToDelete in di.EnumerateFiles())
                    {
                        fileToDelete.Delete();
                    }
                    //upoload file 
                    string fileId = Guid.NewGuid().ToString().Replace("-", "");
                    var originalFilename = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                    var fileExtension = Path.GetExtension(originalFilename);
                    fileId = string.Format("{0}{1}", fileId, fileExtension);
                    var fileUploadPath = Path.Combine(uploadPath, fileId);
                    using (var stream = new FileStream(fileUploadPath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                    return StatusCode(StatusCodes.Status200OK);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
            return StatusCode(StatusCodes.Status400BadRequest);
        }

        //{
        //    if (string.IsNullOrEmpty(file?.ContentType) || (file.Length == 0)) return BadRequest(new ApiError("Image provided is invalid"));

        //    var size = file.Length;

        //    if (size > Convert.ToInt64(Startup.Configuration["MaxImageUploadSize"])) return BadRequest(new ApiError("Image size greater than allowed size"));

        //    using (var memoryStream = new MemoryStream())
        //    {
        //        var existingImage = _context.MyTailorIdentityUserPhotos.FirstOrDefault(i => i.MyTailorIdentityUserId == User.GetUserId());

        //        await file.CopyToAsync(memoryStream);

        //        if (existingImage == null)
        //        {
        //            var userImage = new MyTailorIdentityUserPhoto
        //            {
        //                ContentType = file.ContentType,
        //                Content = memoryStream.ToArray(),
        //                MyTailorIdentityUserId = User.GetUserId()
        //            };
        //            _context.MyTailorIdentityUserPhotos.Add(userImage);
        //        }
        //        else
        //        {
        //            existingImage.ContentType = file.ContentType;
        //            existingImage.Content = memoryStream.ToArray();
        //            _context.MyTailorIdentityUserPhotos.Update(existingImage);
        //        }
        //        await _context.SaveChangesAsync();
        //    }

        //    return NoContent();
        //}
        // return Ok("");

        //var profileImage = _context.MyTailorIdentityUserPhotos.Include(i => i.MyTailorIdentityUser).FirstOrDefault(i => i.MyTailorIdentityUser.Id == User.GetUserId());
        //if (profileImage == null)
        //{
        //    return NotFound();
        //}
        //Ok(Convert.ToBase64String(profileImage.Content));
        //throw new NotImplementedException();
        // return Ok("");




        [HttpPost("transfercurrentuserastailor")]
        public async Task<IActionResult> TransferCurrentUserAsTailor()
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser != null)
            {
                if (HttpContext.User.IsUser())
                {
                    currentUser.ExpiryDateTime = System.DateTime.UtcNow.AddMonths(1);
                    var result = await _userManager.UpdateAsync(currentUser);
                    if (result.Succeeded)
                    {
                        //var rolesForUser = await _userManager.remo.GetRolesAsync(currentUser);
                        await _userManager.RemoveFromRoleAsync(currentUser, "User");
                        await _userManager.AddToRoleAsync(currentUser, "Tailor");
                        InsertTailorExtraInfo(currentUser);
                        await _signInManager.SignOutAsync();

                        return StatusCode(StatusCodes.Status200OK);
                    }
                }
                else
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "User is not in user role ");
                }
            }
            return StatusCode(StatusCodes.Status400BadRequest);
        }
        [HttpPost("deletecurrentuser")]
        public async Task<IActionResult> DeleteCurrentUser()
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser != null)
            {
                //Todo: also delete user extra info
                await _userExtraInfoRepository.DeleteByIdAsync(currentUser.Id);
                var logins = await _userManager.GetLoginsAsync(currentUser);
                var rolesForUser = await _userManager.GetRolesAsync(currentUser);

                using (var transaction = _context.Database.BeginTransaction())
                {
                    IdentityResult result = IdentityResult.Success;
                    foreach (var login in logins)
                    {
                        result = await _userManager.RemoveLoginAsync(currentUser, login.LoginProvider, login.ProviderKey);
                        if (result != IdentityResult.Success)
                            break;
                    }
                    if (result == IdentityResult.Success)
                    {
                        foreach (var item in rolesForUser)
                        {
                            result = await _userManager.RemoveFromRoleAsync(currentUser, item);
                            if (result != IdentityResult.Success)
                                break;
                        }
                    }
                    if (result == IdentityResult.Success)
                    {

                        result = await _userManager.DeleteAsync(currentUser);
                        if (result == IdentityResult.Success)
                            transaction.Commit(); //only commit if user and all his logins/roles have been deleted  
                        await _signInManager.SignOutAsync();
                        return StatusCode(StatusCodes.Status204NoContent);
                    }
                }
            }
            return StatusCode(StatusCodes.Status400BadRequest);
        }

        /// <summary>
        /// get current user logins 
        /// </summary>
        /// <returns></returns>
        [HttpGet("getlogins")]
        public async Task<IActionResult> GetLogins()
        {
            var user = await GetCurrentUserAsync();
            return Ok(await _userManager.GetLoginsAsync(user));
        }

        /// <summary>
        /// Remove current user logins 
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        [HttpPost("removelogin")]
        public async Task<IActionResult> RemoveLogin([FromBody]RemoveLoginViewModel account)
        {
            var user = await GetCurrentUserAsync();
            var result = await _userManager.RemoveLoginAsync(user, account.LoginProvider, account.ProviderKey);
            if (result.Succeeded)
            {
                return NoContent();
            }
            return BadRequest(new ApiError("Login cannot be removed"));
        }

        /// <summary>
        /// Manage current user logins 
        /// </summary>
        /// <returns></returns>
        [HttpGet("managelogins")]
        public async Task<IActionResult> ManageLogins()
        {
            var user = await GetCurrentUserAsync();
            var userLogins = await _userManager.GetLoginsAsync(user);
            var schemes = await _signInManager.GetExternalAuthenticationSchemesAsync();
            var otherLogins = schemes.Where(auth => userLogins.All(ul => auth.Name != ul.LoginProvider)).ToList();
            // ViewData["ShowRemoveButton"] = user.PasswordHash != null || userLogins.Count > 1;
            return Ok(new ManageLoginsViewModel
            {
                CurrentLogins = userLogins,
                OtherLogins = otherLogins
            });
        }

        [HttpPost("linklogin")]
        public IActionResult LinkLogin(string provider)
        {
            // Request a redirect to the external login provider to link a login for the current user
            var redirectUrl = Url.Action("LinkLoginCallback", "Manage");
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl, _userManager.GetUserId(User));
            return Challenge(properties, provider);
        }

        [HttpGet("linklogincallback")]
        public async Task<ActionResult> LinkLoginCallback()
        {
            var user = await GetCurrentUserAsync();
            var info = await _signInManager.GetExternalLoginInfoAsync(await _userManager.GetUserIdAsync(user));
            if (info == null)
            {
                return BadRequest(new ApiError("Unable to find linked login info"));
            }
            var result = await _userManager.AddLoginAsync(user, info);
            if (result.Succeeded)
            {
                return NoContent();
            }
            return BadRequest(new ApiError("Unable to link login"));

        }

        [HttpPost("twofactorauthentication")]
        public async Task<IActionResult> TwoFactorAuthentication()
        {
            var user = await GetCurrentUserAsync();

            var model = new TwoFactorAuthenticationViewModel
            {
                HasAuthenticator = await _userManager.GetAuthenticatorKeyAsync(user) != null,
                Is2faEnabled = user.TwoFactorEnabled,
                RecoveryCodesLeft = await _userManager.CountRecoveryCodesAsync(user),
            };

            return Ok(model);
        }

        [HttpPost("disable2fa")]
        public async Task<IActionResult> Disable2fa()
        {
            var user = await GetCurrentUserAsync();

            var disable2faResult = await _userManager.SetTwoFactorEnabledAsync(user, false);
            if (!disable2faResult.Succeeded)
            {
                return BadRequest(new ApiError($"Unexpected error occured disabling 2FA for user with ID '{user.Id}'."));
            }

            _logger.LogInformation("User with ID {UserId} has disabled 2fa.", user.Id);

            return NoContent();
        }

        [HttpGet("enableauthenticator")]
        public async Task<IActionResult> EnableAuthenticator()
        {
            var user = await GetCurrentUserAsync();

            var unformattedKey = await _userManager.GetAuthenticatorKeyAsync(user);
            if (string.IsNullOrEmpty(unformattedKey))
            {
                await _userManager.ResetAuthenticatorKeyAsync(user);
                unformattedKey = await _userManager.GetAuthenticatorKeyAsync(user);
            }

            var model = new EnableAuthenticatorViewModel
            {
                SharedKey = FormatKey(unformattedKey),
                AuthenticatorUri = GenerateQrCodeUri(user.Email, unformattedKey)
            };

            return Ok(model);
        }

        [HttpPost("enableauthenticator")]
        public async Task<IActionResult> EnableAuthenticator([FromBody]EnableAuthenticatorViewModel model)
        {

            var user = await GetCurrentUserAsync();

            // Strip spaces and hypens
            var verificationCode = model.Code.Replace(" ", string.Empty).Replace("-", string.Empty);

            var is2faTokenValid = await _userManager.VerifyTwoFactorTokenAsync(
                user, _userManager.Options.Tokens.AuthenticatorTokenProvider, verificationCode);

            if (!is2faTokenValid)
            {
                ModelState.AddModelError("model.Code", "Verification code is invalid.");
                return BadRequest(new ApiError(ModelState));
            }

            await _userManager.SetTwoFactorEnabledAsync(user, true);
            _logger.LogInformation("User with ID {UserId} has enabled 2FA with an authenticator app.", user.Id);
            return NoContent();
        }

        [HttpPost("resetauthenticator")]
        public async Task<IActionResult> ResetAuthenticator()
        {
            var user = await GetCurrentUserAsync();

            await _userManager.SetTwoFactorEnabledAsync(user, false);
            await _userManager.ResetAuthenticatorKeyAsync(user);
            _logger.LogInformation("User with id '{UserId}' has reset their authentication app key.", user.Id);

            return NoContent();
        }

        [HttpPost("generaterecoverycodes")]
        public async Task<IActionResult> GenerateRecoveryCodes()
        {
            var user = await GetCurrentUserAsync();

            if (!user.TwoFactorEnabled)
            {
                return BadRequest(new ApiError($"Cannot generate recovery codes for user with ID '{user.Id}' as they do not have 2FA enabled."));
            }

            var recoveryCodes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);
            var model = new GenerateRecoveryCodesViewModel { RecoveryCodes = recoveryCodes.ToArray() };

            _logger.LogInformation("User with ID {UserId} has generated new 2FA recovery codes.", user.Id);

            return Ok(model);
        }
        #region Helpers

        private Task<MyTailorIdentityUser> GetCurrentUserAsync()
        {
            return _userManager.GetUserAsync(HttpContext.User);
        }

        private string FormatKey(string unformattedKey)
        {
            var result = new StringBuilder();
            int currentPosition = 0;
            while (currentPosition + 4 < unformattedKey.Length)
            {
                result.Append(unformattedKey.Substring(currentPosition, 4)).Append(" ");
                currentPosition += 4;
            }
            if (currentPosition < unformattedKey.Length)
            {
                result.Append(unformattedKey.Substring(currentPosition));
            }

            return result.ToString().ToLowerInvariant();
        }

        private int InsertTailorExtraInfo(MyTailorIdentityUser user)
        {
            var tailorBusinessInfo = new entity.TailorBusinessInfoEntity
            {
                IdentityUserId = user.Id,
                CountryId = user.CountryId, 
                BusinessName = user.FirstName, 
                BusinessPhoneNumber2 = user.PhoneNumber
            };
            return _tailorBusinessInfoRepository.InsertAsync(tailorBusinessInfo).Result.Value;
        }

        private string GenerateQrCodeUri(string email, string unformattedKey)
        {
            return string.Format(
                AuthenicatorUriFormat,
                _urlEncoder.Encode("AspNetCoreSpa"),
                _urlEncoder.Encode(email),
                unformattedKey);
        }
        #endregion

        #region openIdConfigure db section  methods 

        private async Task<string> CreateRoles()
        {
            try
            {
                var admin = new MyTailorIdentityRole
                {
                    ConcurrencyStamp = DateTime.Now.Ticks.ToString(),
                    Description = "administrator role",
                    Name = "Admin"
                };
                await _accountManager.CreateRoleAsync(admin);

                var Tailor = new MyTailorIdentityRole
                {
                    ConcurrencyStamp = DateTime.Now.Ticks.ToString(),
                    Description = "Tailor role",
                    Name = "Tailor"
                };
                await _accountManager.CreateRoleAsync(Tailor);


                var Tailorworker = new MyTailorIdentityRole
                {
                    ConcurrencyStamp = DateTime.Now.Ticks.ToString(),
                    Description = "Tailorworker",
                    Name = "Tailorworker"
                };
                await _accountManager.CreateRoleAsync(Tailorworker);


                var Superadmin = new MyTailorIdentityRole
                {
                    ConcurrencyStamp = DateTime.Now.Ticks.ToString(),
                    Description = "Superadmin",
                    Name = "Superadmin"
                };
                await _accountManager.CreateRoleAsync(Superadmin);
                return "";
            }
            catch (Exception ex)
            {
                return "";

            }
        }


        //insert spa
        private async Task AddOpenIdConnectOptions(IServiceScope services, CancellationToken cancellationToken)
        {
            var manager = services.ServiceProvider.GetService<OpenIddictApplicationManager<OpenIddictApplication>>();

            //var app = await manager.FindByClientIdAsync("MyTailorwebaspnetcorespa", cancellationToken);

            //await manager.DeleteAsync(app, cancellationToken);

            if (await manager.FindByClientIdAsync("MyTailorwebaspnetcorespa", cancellationToken) == null)
            {
                //aspnetcorespa
                var host = _appSettings.Value.BaseUrls.Web.ToString();
                var descriptor = new OpenIddictApplicationDescriptor
                {
                    ClientId = "MyTailorwebaspnetcorespa",
                    DisplayName = "MyTailor",
                    PostLogoutRedirectUris = { new Uri($"{host}/signout-oidc") },
                    RedirectUris = { new Uri(host) },
                    Permissions =
                    {
                        OpenIddictConstants.Permissions.Endpoints.Authorization,
                        OpenIddictConstants.Permissions.Endpoints.Token,
                        OpenIddictConstants.Permissions.GrantTypes.Implicit,
                        OpenIddictConstants.Permissions.GrantTypes.Password,
                        OpenIddictConstants.Permissions.GrantTypes.RefreshToken
                    }
                };
                await manager.CreateAsync(descriptor, cancellationToken);
            }
        }
        #endregion
        // RedirectUris = { new Uri($"{host}/signin-oidc") }
        ////Configuration["AppSettings:BaseUrls:Web"].ToString();
    }
}
