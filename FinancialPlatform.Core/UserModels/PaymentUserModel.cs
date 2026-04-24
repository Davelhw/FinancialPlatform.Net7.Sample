using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialPlatform.Core.UserModels
{
    [Table("TPayUsers")]
    public class PaymentUserModel : IdentityUser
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
