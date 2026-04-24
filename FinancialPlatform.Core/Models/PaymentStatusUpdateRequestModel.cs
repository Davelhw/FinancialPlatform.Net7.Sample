using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialPlatform.Core.Models
{
    public class PaymentStatusUpdateRequestModel
    {
        public string ChannelCode { get; set; }
        public string ApiKey { get; set; }
        public string ApiSecret { get; set; }
        public string MerchantRefId { get; set; }
        public string TopUpStatus { get; set; }
    }
}
