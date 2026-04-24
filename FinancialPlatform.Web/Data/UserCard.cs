namespace FinancialPlatform.Web.Data
{
    public class UserCard
    {
        public long Id { get; set; }
        public string UserId { get; set; }
        public string NameOnCard { get; set; }
        public string CardNo { get; set; }
        public string CardNoCheck { get; set; }
        public string CardCVV { get; set; }
        public string AuthorizedCode { get; set; }
        public decimal TransactionLimit { get; set; }
        public decimal DailyLimit { get; set; }
        public DateTime CreatedDt { get; set; }
        public bool IsActive { get; set; }
        public Int16 CardStatus { get; set; }
        public string WalletCode { get; set; }

    }
}
