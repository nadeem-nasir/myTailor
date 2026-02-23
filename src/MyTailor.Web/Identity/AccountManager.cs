using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyTailor.Core.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using MyTailor.Web.Extensions;
namespace MyTailor.Web.Identity
{
    public class AccountManager : IAccountManager
    {
        private readonly MyTailorIdentityContext _context;
        private readonly UserManager<MyTailorIdentityUser> _userManager;
        private readonly RoleManager<MyTailorIdentityRole> _roleManager;
        private readonly ITailorWorkerRepository _tailorWorkerRepository;
        // // _context.CurrentUserId = httpAccessor.HttpContext?.User.FindFirst(OpenIdConnectConstants.Claims.Subject)?.Value?.Trim();
        public AccountManager(MyTailorIdentityContext context,
            UserManager<MyTailorIdentityUser> userManager,
            RoleManager<MyTailorIdentityRole> roleManager, ITailorWorkerRepository tailorWorkerRepository)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            this._tailorWorkerRepository = tailorWorkerRepository;
        }

        #region Users method

        public async Task<MyTailorIdentityUser> GetCurrentUserAsync(ClaimsPrincipal principal)
        {
            return await _userManager.GetUserAsync(principal);
        }

        public int GetCurrentUserTailorIdAsync(ClaimsPrincipal principal)
        {
            if (principal == null)
                throw new ArgumentNullException(nameof(principal));
            if (principal.IsTailor())
            {
                return principal.GetUserId();
            }
            else if(principal.IsTailorworker())
            {
                //get tailor worker and return the tailor id 
                var worker = _tailorWorkerRepository.GetByIdAsync(principal.GetUserId()).Result;
                return worker.TailorIdentityUserId.Value;
            }
            return 0;
        }

        public async Task<MyTailorIdentityUser> GetUserByIdAsync(string userId)
        {
            return await _userManager.FindByIdAsync(userId);
        }


        public async Task<MyTailorIdentityUser> GetUserByUserNameAsync(string userName)
        {
            return await _userManager.FindByNameAsync(userName);
        }

        public async Task<MyTailorIdentityUser> GetUserByEmailAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }

        public async Task<IList<string>> GetUserRolesAsync(MyTailorIdentityUser user)
        {
            return await _userManager.GetRolesAsync(user);
        }

        #endregion
        #region Roles method 
        public async Task<MyTailorIdentityRole> GetRoleByIdAsync(string roleId)
        {
            return await _roleManager.FindByIdAsync(roleId);
        }


        public async Task<MyTailorIdentityRole> GetRoleByNameAsync(string roleName)
        {
            return await _roleManager.FindByNameAsync(roleName);
        }

        public async Task<List<MyTailorIdentityRole>> GetRoleByNameAsync(List<string> roleName)
        {
            try
            {
                var role = await _context.Roles

                    .Where(r => roleName.Contains(r.Name))
                    .ToListAsync();
                return role;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<Tuple<bool, string[]>> DeleteRoleAsync(string roleName)
        {
            var role = await _roleManager.FindByNameAsync(roleName);
            if (role != null)
                return await DeleteRoleAsync(role);
            return Tuple.Create(true, new string[] { });
        }


        public async Task<Tuple<bool, string[]>> DeleteRoleAsync(MyTailorIdentityRole role)
        {
            var result = await _roleManager.DeleteAsync(role);
            return Tuple.Create(result.Succeeded, result.Errors.Select(e => e.Description).ToArray());
        }

        public async Task<Tuple<bool, string[]>> CreateRoleAsync(MyTailorIdentityRole role)
        {
            var result = await _roleManager.CreateAsync(role);
            if (!result.Succeeded)
            {
                return Tuple.Create(false, result.Errors.Select(e => e.Description).ToArray());
            }
            return Tuple.Create(true, new string[] { });
        }
        #endregion
    }
}
