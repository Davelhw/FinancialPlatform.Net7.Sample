using System;
using System.Collections.Generic;

namespace FinancialPlatform.Web.Data
{
    public partial class TransMaster
    {
        public long Id { get; set; }
        public DateTime TransDate { get; set; }
        public string UserId { get; set; } = null!;
        public string ByUserId { get; set; } = null!;
        public string? TransType { get; set; }
        public string? TransDesc { get; set; }
        public string? WalletCode { get; set; }
        public decimal? WalletAmount { get; set; }
        public string? Remarks { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public int? Pid { get; set; }
        public string? TuserId { get; set; }
    }
}
