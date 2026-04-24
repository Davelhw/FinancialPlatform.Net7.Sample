using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialPlatform.Core.Models
{
    public class PaymentMethodModel
    {
        [Key]
        public string PMCode { get; set; }
        public string PMDesc { get; set; }
        public Int16 Seq { get; set; }
        public Int16 IsActive { get; set; }
        public string CssClass { get; set; }
        public string ImgUrl { get; set; }
        public DateTime CreatedDt { get; set; }

    }
}
