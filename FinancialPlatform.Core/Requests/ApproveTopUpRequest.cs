using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialPlatform.Core.Requests
{
    public class ApproveTopUpRequest
    {
        public long ReqId { get; set; }
        public string ApproveReqStatus { get; set; }
        public string ReasonCode { get; set; }
        public string Remarks { get; set; }
        public string AdmUID { get; set; }
    }
}
