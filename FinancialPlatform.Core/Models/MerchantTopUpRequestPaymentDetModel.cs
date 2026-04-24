using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialPlatform.Core.Models
{
    public class MerchantTopUpRequestPaymentDetModel
    {
        public long ReqId { get; set; }
        public DateTime CreatedDt { get; set; }

        public string MerchantCode { get; set; }
        public string MerchantRefId { get; set; }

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
        public string ReqStatus { get; set; }
        public string TopUpStatusDesc { get; set; }
        
        public string MerchantTopUpUrl { get; set; }
        public string ReqToken { get; set; }
        public string Remarks { get; set; }

        public long PayId { get; set; }
        public string MBCode { get; set; }
        public string PMCode { get; set; }
        public DateTime PaymentDt { get; set; }
        public string PaymentRefNo { get; set; }
        public string PaymentImgPath { get; set; }
        public string PaymentImgVirtualPath { get; set; }
        public string PaymentImgOriFilename { get; set; }
        public string PaymentImgNewFilename { get; set; }
        public byte[] PaymentImg { get; set; }
        public string BankCode { get; set; }
        public Int16 IsActive { get; set; }
        public string AccountName { get; set; }
        public string AccountNo { get; set; }
        public decimal TransactionLimit { get; set; }
        public decimal DailyLimit { get; set; }
        public decimal MonthlyLimit { get; set; }
        public decimal AccumulatedLimit { get; set; }
        public string PMDesc { get; set; }


    }
}
