using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialPlatform.Core.Responses
{
    public class PaymentStatusUpdateResponse
    {
        public string ChannelCode { get; set; }
        public string ApiKey { get; set; }
        public string ApiSecret { get; set; }
        public string MerchantRefId { get; set; }
        public string TopUpStatus { get; set; }
        public DateTime UpdateDt { get; set; }
        public string StatusMessage { get; set; }
        public string MerchantTopUpUrl { get; set; }
        public string MerchantResponseUrl { get; set; }
        public string MerchantBaseUrl { get; set; }
        public string MerchantStatusUpdateUrl { get; set; }

    }
}
