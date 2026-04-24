using Microsoft.AspNetCore.Identity;

namespace FinancialPlatform.Admin.Data
{
    public class ApplicationUser : IdentityUser
    {
        public string ParentID { get; set; }
        public string ReferralCode { get; set; }
        public string NickName { get; set; }
        public string CountryCode { get; set; } = "MY";
        public DateTime CreatedDateTime { get; set; }
        public bool ChgLPwd { get; set; } = false;
        public bool ChgSPwd { get; set; } = false;
        public Int16 ActiveStatus { get; set; } = 0;

    }
}
