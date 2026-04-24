using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialPlatform.Core.Models
{
    public class MerchantTopUpRequestModel
    {

        public string ApiKey { get; set; }
        public string ApiSecret { get; set; }

        public string MerchantRefId { get; set; }

        //CurrencyCode:
        //60=MYR
        //62=IDR
        //65=SGD
        //66=THB
        //86=RMB
        //855=CAMBODIA
        public string CurrencyCode { get; set; }

        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal RequestAmt { get; set; }

        //JSON DateTime format
        public DateTime RequestDateTime { get; set; }

        public string RequesterIp { get; set; }

        //ApiKey.tolower + "|" + MerchantRefId.tolower + "|" + CurrencyCode + "|" + RequestAmt.format("00000000.00") + "|" + RequestDateTime.format("yyyyMMddhhmmss")
        public string CheckSum { get; set; }
        public string MUserId { get; set; }
        public string TUserId { get; set; }
        public string AuthToken { get; set; }

        public string RequesterName { get; set; }

        //public bool HasPaymentAccount { get; set; }

        //public string PaymentAcctToken { get; set; }

    }
}
