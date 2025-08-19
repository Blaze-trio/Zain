namespace Zain.Models
{
    public class AdminDashboard
    {
        public IEnumerable<AllCustomerAccount> CustomerAccounts { get; set; }
        public IEnumerable<ViewPhysicalStoreVouchers> Vouchers { get; set; }
        public IEnumerable<viewallResolvedTickets> Tickets { get; set; }
        public IEnumerable<ViewCustomerWallet> ViewCustomerWallets { get; set; }
        public List<AccountUsagePlanResult> AccountUsageResults { get; set; }
        public List<AccountPlandateResult> AccountPlandateResults { get; set; }
        public List<Account_SMS_OffersResult> AccountSMSOffersResults { get; set; }
        public List<AccountPlanResult> AccountPlanResults { get; set; }
    }

}
