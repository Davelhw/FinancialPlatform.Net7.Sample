using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinancialPlatform.Core.Models.Enums;

namespace FinancialPlatform.Core.Models
{
    public class MerchantTopUpResponseModel
    {
        public string MerchantRefId { get; set; }
        public string TopUpStatus { get; set; }
        public string TopUpStatusCode { get; set; }
        public string TopUpStatusMsg { get; set; }
        public string TopUpUrl { get; set; }
        public string Token { get; set; }

    }

}
