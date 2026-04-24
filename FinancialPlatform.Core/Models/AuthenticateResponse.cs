using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialPlatform.Core.Models
{
    public class AuthenticateResponse
    {
        public string AdmUID { get; set; }
        public string AdmUsername { get; set; }
        public string AdmCallName { get; set; }
        public DateTime AdmCreatedDt { get; set; }
        public AdminRole AdmRole { get; set; }
        public UserStatus AdmUStatus { get; set; }
        public string Token { get; set; }

        public AuthenticateResponse(AdminUser adminUser, string token)
        {
            AdmUID = adminUser.AdmUID;
            AdmUsername = adminUser.AdmUsername;
            AdmCallName = adminUser.AdmCallName;
            AdmCreatedDt = adminUser.AdmCreatedDt;
            AdmRole = adminUser.AdmRole;
            AdmUStatus = adminUser.AdmUStatus;
            Token = token;
        }

    }
}
