using System.ComponentModel.DataAnnotations;

namespace FinancialPlatform.Web.Dtos
{
    public class MerchantTopUpDetailsDto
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
        public string RequesterName { get; set; }
        public string ReqStatus { get; set; }
        public string TopUpStatusDesc { get; set; }
        public string Remarks { get; set; }


    }
}
