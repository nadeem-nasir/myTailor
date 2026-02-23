using System.Collections.Generic;

using Microsoft.AspNetCore.Mvc;
using MyTailor.Web.Identity;

namespace MyTailor.Web.Controllers.WebControllers
{
    public class AppUtils
    {
        internal static IActionResult SignIn(MyTailorIdentityUser user, IList<string> roles)
        {
            var userResult = new { User = new { DisplayName = user.UserName, Roles = roles } };
            return new ObjectResult(userResult);
        }

    }
}