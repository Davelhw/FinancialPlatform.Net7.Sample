using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialPlatform.Core.Models
{
    public class BankListModel
    {
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string AccountNoRegex { get; set; }
        public Int16 Seq { get; set; }
        public Int16 BStatus { get; set; }
        public string CssClass { get; set; }
        public string ImgUrl { get; set; }
        public DateTime CreatedDt { get; set; }

    }
}
