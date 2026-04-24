using FinancialPlatform.Admin.DbContexts;
using FinancialPlatform.Admin.Helpers;
using FinancialPlatform.Admin.Models;
using FinancialPlatform.Admin.InputModels;
using FinancialPlatform.Admin.Models;
using FinancialPlatform.Admin.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using FinancialPlatform.Admin.Responses;
using FinancialPlatform.Admin.Exceptions;

namespace FinancialPlatform.Admin.Services
{
    public interface IAdminUserService
    {
        Task<AdminUser> GetByIdAsync(string admUID);
        Task<UserManagerResponse> LoginUserAsync(ClassLibrary.Models.AuthenticateRequest model);
    }

    public class AdminUserService : IAdminUserService
    {

        private readonly AppSettings _appSettings;
        private readonly ISqlDataAccess _sql;

        private readonly string sql_QueryAdmUser_AdmUID = "select * from AdmUser where AdmUID = AdmUID";
        private readonly string sql_QueryAdmUser_Username = "select * from AdmUser where AdmUsername = AdmUsername";
        private readonly string sp_Adm_Q_ActiveMemberCntTopUpAmt = "Adm_Q_ActiveMemberCntTopUpAmt";
        private readonly string sql_P_CreateDrawResult = "P_CreateDrawResult";

        public AdminUserService(IOptions<AppSettings> appSettings, ISqlDataAccess sql)
        {
            _appSettings = appSettings.Value;
            _sql = sql;
        }

        //public async Task<AuthenticateResponse> Authenticate(AuthenticateRequest model)
        //{

        //    List<AdminUser> admUsers = await _sql.LoadDataSQLAsync<AdminUser, dynamic>(sql_QueryAdmUser_Username, new { model.Username });

        //    // return null if user not found
        //    if (admUsers == null) return null;

        //    // authentication successful so generate jwt token
        //    var token = generateJwtToken(admUsers[0]);

        //    return new AuthenticateResponse(admUsers[0], token);
        //}

        //public IEnumerable<AdminUser> GetAll()
        //{
        //    return _appDbContext.AdmUser;
        //}

        //sql_QueryAdmUser_AdmUID
        public async Task<AdminUser> GetByIdAsync(string admUID)
        {
            List<AdminUser> admUsers = await _sql.LoadDataSQLAsync<AdminUser, dynamic>(sql_QueryAdmUser_AdmUID, new { admUID });

            return admUsers[0];
        }

        // helper methods

        private string generateJwtToken(AdminUser adminUser)
        {
            // generate token that is valid for 7 days
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_appSettings.Secret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] { new Claim("admUID", adminUser.AdmUID) }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public async Task<UserManagerResponse> LoginUserAsync(ClassLibrary.Models.AuthenticateRequest model)
        {
            List<AdminUser> admUsers = await _sql.LoadDataSQLAsync<AdminUser, dynamic>(sql_QueryAdmUser_Username, new { AdmUsername = model.Username });

            if (admUsers.Count == 0)
            {
                throw new NotFoundException($"Username or password is invalid");
            }

            if (admUsers[0].AdmPassword != model.Password)
            {
                throw new NotFoundException($"Username or password is invalid");
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, model.Username),
                new Claim(ClaimTypes.NameIdentifier, admUsers[0].AdmUID),
                new Claim(ClaimTypes.GivenName, admUsers[0].AdmCallName),
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_appSettings.Secret));

            var token = new JwtSecurityToken(
                issuer: _appSettings.Issuer,
                audience: _appSettings.Audience,
                claims: claims,
                expires: DateTime.Now.AddDays(30),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            string tokenAsString = new JwtSecurityTokenHandler().WriteToken(token);

            return new UserManagerResponse
            {
                UserInfo = claims.ToDictionary(c => c.Type, c => c.Value),
                Message = tokenAsString,
                IsSuccess = true,
                ExpireDate = token.ValidTo
            };
        }
    }
}
