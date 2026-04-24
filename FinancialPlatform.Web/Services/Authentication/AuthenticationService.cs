using Blazored.LocalStorage;
using FinancialPlatform.Web.Data;
using FinancialPlatform.Web.Models.User;
using FinancialPlatform.Web.Providers;
using FinancialPlatform.Web.Static;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FinancialPlatform.Web.Services.Authentication
{
    public class AuthenticationService 
    {

        private readonly ILogger<AuthenticationService> _logger;
        private readonly ILocalStorageService localStorage;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AuthenticationStateProvider authenticationStateProvider;
        private readonly IConfiguration configuration;

        public AuthenticationService(ILogger<AuthenticationService> _logger, 
            ILocalStorageService localStorage,
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            AuthenticationStateProvider authenticationStateProvider,
            IConfiguration configuration)
        {
            this._logger = _logger;
            this.localStorage = localStorage;
            this._signInManager = signInManager;
            this._userManager = userManager;
            this.authenticationStateProvider = authenticationStateProvider;
            this.configuration = configuration;
        }

        public async Task<Response<AuthResponse>> AuthenticateAsync(LoginUserDto loginModel)
        {
            Response<AuthResponse> response = new();
            try
            {

                //var result = await httpClient.LoginAsync(loginModel);
                var result = await _signInManager.PasswordSignInAsync(loginModel.Username, loginModel.Password, loginModel.RememberMe, lockoutOnFailure: false);
                if (result.Succeeded)
                {
                    _logger.LogInformation("User logged in.");
                    var user = _signInManager.UserManager.Users.FirstOrDefault(x => x.UserName == loginModel.Username);
                    string tokenString = await GenerateToken(user);

                    var authResponse = new AuthResponse
                    {
                        Username = user.UserName,
                        Token = tokenString,
                        UserId = user.Id,
                    };


                    response = new Response<AuthResponse>
                    {
                        Data = authResponse,
                        Success = true,
                    };
                    //Store Token
                    await localStorage.SetItemAsync("accessToken", authResponse.Token);

                    //Change auth state of app
                    await ((AppAuthenticationStateProvider)authenticationStateProvider).LoggedIn();

                    return response;
                }

            }
            catch (Exception)
            {
                throw;
            }

            return response;

        }

        public async Task Logout()
        {
            await ((AppAuthenticationStateProvider)authenticationStateProvider).LoggedOut();
        }

        public async Task<string> GenerateToken(ApplicationUser user)
        {
            var securitykey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:Key"]));
            var credentials = new SigningCredentials(securitykey, SecurityAlgorithms.HmacSha256);

            var roles = await _userManager.GetRolesAsync(user);
            var roleClaims = roles.Select(q => new Claim(ClaimTypes.Role, q)).ToList();

            var userClaims = await _userManager.GetClaimsAsync(user);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(CustomClaimTypes.Uid, user.Id)
            }
            .Union(userClaims)
            .Union(roleClaims);

            var token = new JwtSecurityToken(
                issuer: configuration["JwtSettings:Issuer"],
                audience: configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(Convert.ToInt32(configuration["JwtSettings:Duration"])),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

}
