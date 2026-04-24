namespace FinancialPlatform.Admin.Models.User
{
    public class WalletDataDto
    {
        public string Nickname { get; set; }
        public string ParentId { get; set; }
        public string Referral { get; set; }
        public Int16 PurchaseBonusPerc { get; set; } = 0;
        public string RankCode { get; set; } = "S00";
        public bool IsActive { get; set; } = true;
        public DateTime TransDate { get; set; }
        public string UserId { get; set; }
        public string ByUserId { get; set; }
        public string TransType { get; set; }
        public string TransDesc { get; set; }
        public string WalletCode { get; set; }
        public decimal WalletAmount { get; set; }
        public string Remarks { get; set; }
        public decimal AccountBalance { get; set; }
    }
}
