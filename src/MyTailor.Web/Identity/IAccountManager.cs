using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MyTailor.Web.Identity
{
    public interface IAccountManager
    {
        Task<MyTailorIdentityUser> GetCurrentUserAsync(ClaimsPrincipal principal);
        int GetCurrentUserTailorIdAsync(ClaimsPrincipal principal);
        Task<MyTailorIdentityUser> GetUserByIdAsync(string userId);
        Task<MyTailorIdentityUser> GetUserByUserNameAsync(string userName);
        Task<MyTailorIdentityUser> GetUserByEmailAsync(string email);
        Task<IList<string>> GetUserRolesAsync(MyTailorIdentityUser user);
        Task<MyTailorIdentityRole> GetRoleByIdAsync(string roleId);
        Task<MyTailorIdentityRole> GetRoleByNameAsync(string roleName);
        Task<List<MyTailorIdentityRole>> GetRoleByNameAsync(List<string> roleName);
        Task<Tuple<bool, string[]>> DeleteRoleAsync(string roleName);
        Task<Tuple<bool, string[]>> DeleteRoleAsync(MyTailorIdentityRole role);
        Task<Tuple<bool, string[]>> CreateRoleAsync(MyTailorIdentityRole role);


    }
}
