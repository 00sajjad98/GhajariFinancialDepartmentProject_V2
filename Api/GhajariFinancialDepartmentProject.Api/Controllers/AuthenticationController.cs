using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Domain.DTOs.Authentication;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GhajariFinancialDepartmentProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly UserManager<Users> _userManager;
        private readonly SignInManager<Users> _signInManager;
        private readonly IDapperGenericRepository<UserPermission> _userPermissions;
        private readonly IDapperGenericRepository<Permission> _permission;
        private readonly IDapperGenericRepository<PermissionConnectedTogether> _permissionConnect;

        public AuthenticationController(UserManager<Users> userManager,  SignInManager<Users> signInManager, IDapperGenericRepository<UserPermission> userPermissionDapper, IDapperGenericRepository<Permission> permission, IDapperGenericRepository<PermissionConnectedTogether> permissionConnect)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _userPermissions = userPermissionDapper;
            _permission = permission;
            _permissionConnect = permissionConnect;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Login")]
        public async Task<IActionResult> Login(LoginDto viewModel, string returnUrl)
        {
            Users user = _userManager.Users.FirstOrDefault(e => e.PhoneNumber == viewModel.Mobile);

            if (user == null)
            {
                return StatusCode(400, "کاربری با این مشخصات یافت نشد");
            }

            bool checkPassword = await _userManager.CheckPasswordAsync(user, viewModel.Password);

            if (checkPassword == false)
            {
                return StatusCode(400, "کاربری با این مشخصات یافت نشد");
            }

            Microsoft.AspNetCore.Identity.SignInResult signInResult = await _signInManager.PasswordSignInAsync(user, viewModel.Password, false, false);

            if (signInResult == Microsoft.AspNetCore.Identity.SignInResult.Success)
            {
                var usersFromPermissions = await _userPermissions.GetAllEntitiesAsync<UserPermission>("UserPermissionStoreProcedure");
                usersFromPermissions = usersFromPermissions.Where(e => e.UserId == user.Id).ToList();
                var permissions = await _permission.GetAllEntitiesAsync<Permission>("PermissionStoreProcedure");
                var roles = permissions.Where(e => usersFromPermissions.Any(f => f.PermissionId == e.Id)).ToList();
                foreach (var role in roles)
                {
                    ClaimsIdentity cliam = new ClaimsIdentity(new[] {
                             new Claim(ClaimTypes.NameIdentifier,user.Id),
                             new Claim(ClaimTypes.Role, role.EnglishName),
                             new Claim(ClaimTypes.Uri, user.ImageName),
                             new Claim(ClaimTypes.MobilePhone, user.PhoneNumber),
                             new Claim(ClaimTypes.Name, user.FirstName + " " + user.lastName ),

                        });
                    HttpContext.User.AddIdentity(cliam);
                }

                if (Url.IsLocalUrl(returnUrl))
                {
                    return StatusCode(200, $"{user.FirstName + " " + user.lastName} عزیز خوش آمدید");
                }
                else
                {
                    return StatusCode(400, "خطا");
                }
            }
            else
            {
                return StatusCode(400, "متاسفانه درخواست شما توسط سیستم رد شد");
            }

        }


        #region SignOut

        [HttpPost]
        [Route("SignOut")]
        public async Task<IActionResult> SignOut()
        {
            if (_signInManager.IsSignedIn(User))
            {
                await _signInManager.SignOutAsync();
            }

            return StatusCode(200);
        }

        #endregion



    }
}
