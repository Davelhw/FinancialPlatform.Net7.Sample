using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialPlatform.Web.Models
{
    public class MerchantTopUpRequestDataModel
    {
        [Key]
        public long ReqId { get; set; }
        public DateTime CreatedDt { get; set; }

        public string MerchantCode { get; set; }
        public string MerchantRefId { get; set; }

        public Int16 Seq { get; set; }
        public Int16 MStatus { get; set; }
        public string MerchantName_en { get; set; }
        public string MerchantName_cn { get; set; }
        public string MerchantUrl { get; set; }
        public DateTime MCreatedDt { get; set; }
        public Int16 IsActive { get; set; }
        public string ImgUrl { get; set; }
        public string DataMenu { get; set; }
        public string CssClass { get; set; }
        public Int16 PaymentTimeLimit { get; set; }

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
        public string ReqStatus { get; set; }
        public string TopUpStatusDesc { get; set; }
        public string MerchantTopUpUrl { get; set; }
        public string ReqToken { get; set; }
        public string Remarks { get; set; }

    }
}
