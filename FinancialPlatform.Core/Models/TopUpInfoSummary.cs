using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialPlatform.Core.Models
{
    public class TopUpInfoSummary
    {
        public int NewCnt { get; set; }
        public decimal NewAmt { get; set; }
        public int PendingCnt { get; set; }
        public decimal PendingAmt { get; set; }
        public int UploadedCnt { get; set; }
        public decimal UploadedAmt { get; set; }
        public int CompletedCnt { get; set; }
        public decimal CompletedAmt { get; set; }
        public int FailedCnt { get; set; }
        public decimal FailedAmt { get; set; }

    }
}
