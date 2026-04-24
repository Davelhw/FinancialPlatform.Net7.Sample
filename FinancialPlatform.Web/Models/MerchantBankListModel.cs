using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialPlatform.Web.Models
{
    public class MerchantBankListModel
    {
        [Key]
        public string MBCode { get; set; }
        public string MerchantCode { get; set; }
        public string BankCode { get; set; }
        public string Seq { get; set; }
        public Int16 IsActive { get; set; }
        public string AccountName { get; set; }
        public string AccountNo { get; set; }
        public decimal TransactionLimit { get; set; }
        public decimal DailyLimit { get; set; }
        public decimal MonthlyLimit { get; set; }
        public decimal AccumulatedLimit { get; set; }
        public string MCssClass { get; set; }
        public string MImgUrl { get; set; }
        public DateTime MCreatedDt { get; set; }
        public string BankName { get; set; }
        public Int16 BStatus { get; set; }
        public string CssClass { get; set; }
        public string ImgUrl { get; set; }
        public DateTime CreatedDt { get; set; }
        public decimal DailyLimitAccumulate { get; set; }
        public decimal MonthlyLimitAccumulate { get; set; }
        public decimal TotalAccumulatedLimit { get; set; }
        public string CurrencyCode { get; set; }
    }
}
