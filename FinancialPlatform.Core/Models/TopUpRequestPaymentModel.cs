using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialPlatform.Core.Models
{
    public class TopUpRequestPaymentModel
    {
        [Key]
        public long PayId { get; set; }
        public long ReqId { get; set; }
        public string MBCode { get; set; }
        public string PMCode { get; set; }
        public DateTime PaymentDt { get; set; }
        public string PaymentRefNo { get; set; }
        public string PaymentImgPath { get; set; }
        public string PaymentImgVirtualPath { get; set; }
        public string PaymentImgOriFilename { get; set; }
        public string PaymentImgNewFilename { get; set; }
        public byte[] PaymentImg { get; set; }

    }
}
