using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialPlatform.Core.Requests
{
    public class RejectTopUpRequest
    {
        public long ReqId { get; set; }
        public string RejectReqStatus { get; set; }
        public string ReasonCode { get; set; }
        public string Remarks { get; set; }
        public string AdmUID { get; set; }
    }
}
