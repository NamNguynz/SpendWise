using Microsoft.AspNetCore.Identity;
using SpendWise.Backend.Models.Entities;

namespace SpendWise.Backend.Services
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterAsync(string userName, string fullName, string password);
        Task<SignInResult> LoginAsync(string userName, string password);
        Task LogoutAsync();
    }
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUserEntity> _userManager;
        private readonly SignInManager<AppUserEntity> _signInManager;
        public AuthService(UserManager<AppUserEntity> userManager, SignInManager<AppUserEntity> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }
        public async Task<IdentityResult> RegisterAsync(string userName, string fullName, string password)
        {
            var user = new AppUserEntity
            {
                UserName = userName,
                FullName = fullName
            };
            var result = await _userManager.CreateAsync(user, password);
            return result;
        }
        public async Task<SignInResult> LoginAsync(string userName, string password)
        {
            var result = await _signInManager.PasswordSignInAsync(userName, password, isPersistent: true, lockoutOnFailure: false);
            return result;
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}
