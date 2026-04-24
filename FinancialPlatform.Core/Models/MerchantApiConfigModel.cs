using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialPlatform.Core.Models
{
    public class MerchantApiConfigModel
    {
        public string MerchantCode { get; set; }
        public string ApiKey { get; set; }
        public string ApiSecret { get; set; }
        public string Crypto { get; set; }
        public string EncryptKey { get; set; }
        public string DecryptKey { get; set; }
        public string CurrencyCode { get; set; }
        public string MerchantTopUpUrl { get; set; }


    }
}
