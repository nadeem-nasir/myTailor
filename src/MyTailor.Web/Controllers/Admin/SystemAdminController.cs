using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyTailor.Core.RepositoryInterfaces;
using MyTailor.Web.ApiModels;
using MyTailor.Web.Extensions;
using MyTailor.Web.Identity;

namespace MyTailor.Web.Controllers.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Superadmin")]
    public class SystemAdminController : ControllerBase
    {
        private readonly UserManager<MyTailorIdentityUser> _userManager;
        private readonly IUserPurchaseHistoryRepository _userPurchaseHistoryRepository;
        public SystemAdminController(UserManager<MyTailorIdentityUser> userManager, IUserPurchaseHistoryRepository userPurchaseHistoryRepository)
        {
            _userManager = userManager;
            _userPurchaseHistoryRepository = userPurchaseHistoryRepository;
        }

        [HttpPut("userinfo")]
        public async Task<IActionResult> UserInfo([FromBody]ExtendUserExpiryDate model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "model state is null");
                }
                if (model.NumberOfMonth <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Number Of Month is null");
                }
                if (!ModelState.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, ModelState.Values.SelectMany(x => x.Errors));
                }
                var user = await _userManager.FindByNameAsync(model.Email);
                if (user == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound, "user is null");
                }
                //Get last purchase 
                var SuperAdminId = HttpContext.User.GetUserId(); //Tailorid 

                var previousPurchase = await _userPurchaseHistoryRepository.GetWhereAsync(@"
                                                                  SELECT TOP (1) *  FROM UserPurchaseHistory
                                                                  WHERE TailorIdentityUserId = @TailorIdentityUserId
                                                                  ORDER BY ModifiedDateTime DESC ",
                                                                  new { TailorIdentityUserId = user.Id });

                if (previousPurchase != null && previousPurchase.Count() > 0 && previousPurchase.FirstOrDefault().ModifiedDateTime >= System.DateTime.UtcNow.AddMonths(-1))
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "User already extended in less then 30 days:  " + user.ExpiryDateTime.ToString());
                }
                user.ExpiryDateTime = user.ExpiryDateTime.Value.AddMonths(model.NumberOfMonth);
                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    await _userPurchaseHistoryRepository.InsertAsync(new Core.Entities.UserPurchaseHistoryEntity
                    {
                        TailorIdentityUserId = user.Id,
                        ModifiedSuperAdminId = SuperAdminId,
                        ExtensionPeriodInMonth = model.NumberOfMonth,
                        ModifiedDateTime = System.DateTime.UtcNow
                    });
                    return StatusCode(StatusCodes.Status200OK, user.ExpiryDateTime.ToString());
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}