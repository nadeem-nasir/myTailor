using AspNet.Security.OpenIdConnect.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MyTailor.Web.Extensions
{
    public static class IdentityExtensions
    {
        public static int GetUserId(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            var id = principal.FindFirst(OpenIdConnectConstants.Claims.Subject)?.Value;
            return Convert.ToInt32(id);
        }


        public static int GetUserTailorId(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            if(!principal.HasClaim(c=> c.Type == "MyTailor:TailorId"))
            {
                return 0;
            }
            var id = principal.FindFirst("MyTailor:TailorId")?.Value;
            return Convert.ToInt32(id);
        }

        public static int GetUserCountryId(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            if (!principal.HasClaim(c => c.Type == "MyTailor:CountryId"))
            {
                return 1;
            }
            var id = principal.FindFirst("MyTailor:CountryId")?.Value;
            return Convert.ToInt32(id);
        }

        public static string[] GetRoles(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            return principal.Claims
                .Where(c => c.Type == OpenIdConnectConstants.Claims.Role)
                .Select(c => c.Value)
                .ToArray();
        }

        public static bool IsTailor(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            return principal.IsInRole("Tailor");
        }

        public static bool IsTailorworker(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            return principal.IsInRole("Tailorworker");
        }

        public static bool IsAdmin(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            return principal.IsInRole("Admin");
        }

        public static bool IsUser(this ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            return principal.IsInRole("User");
        }
    }
}
