using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialPlatform.Core.InputModels
{
    public class InputMerchantTopUpPaymentModel
    {
        [Required]
        public long ReqId { get; set; }

        [Required]
        public string MBCode { get; set; }

        [Required]
        public string PMCode { get; set; }

        //public DateTime PaymentDt { get; set; }

        [Required]
        public string PaymentRefNo { get; set; }
        public string PaymentImgPath { get; set; }
        public string PaymentImgVirtualPath { get; set; }
        public string PaymentImgOriFilename { get; set; }
        public string PaymentImgNewFilename { get; set; }
        //public byte[] PaymentImg { get; set; }
        
        public IFormFile PaymentImg { get; set; }

    }
}
