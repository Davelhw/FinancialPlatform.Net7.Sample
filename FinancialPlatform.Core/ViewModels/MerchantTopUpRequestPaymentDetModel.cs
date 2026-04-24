using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialPlatform.Core.ViewModels
{
    public class MerchantTopUpRequestPaymentDetModel
    {
        public long ReqId { get; set; }
        public DateTime CreatedDt { get; set; }
        public string MerchantCode { get; set; }
        public string MerchantRefId { get; set; }
        public string CurrencyCode { get; set; }
        public decimal RequestAmt { get; set; }
        public DateTime RequestDateTime { get; set; }
        public string RequesterIp { get; set; }
        public string CheckSum { get; set; }
        public string MUserId { get; set; }
        public string TUserId { get; set; }
        
        //public object AuthToken { get; set; }
        
        public string RequesterName { get; set; }
        public string ReqStatus { get; set; }
        public string MerchantTopUpUrl { get; set; }
        
        //public object ReqToken { get; set; }

        public long PayId { get; set; }
        public string MBCode { get; set; }
        public string PMCode { get; set; }
        public DateTime PaymentDt { get; set; }
        public string PaymentRefNo { get; set; }
        public string PaymentImgPath { get; set; }
        public string PaymentImgVirtualPath { get; set; }
        public string PaymentImgNewFilename { get; set; }
        
        // public object PaymentImg { get; set; }
        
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
