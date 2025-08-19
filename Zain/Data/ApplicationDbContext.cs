using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Zain.Models;

namespace Zain.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public void InitializeDatabase()
        {
            Console.WriteLine("InitializeDatabase");
            // Ensures the database exists without using migrations
            Database.EnsureCreated();
        }
        public async Task<List<customer_account>> GetAllCustomerAccountsAsync()
        {
            Console.WriteLine("GetAllCustomerAccountsAsync");
            return await customer_account
                .Include(c => c.CustomerProfile) // Include related CustomerProfile data
                .ToListAsync();
        }
        // DbSets for your tables
        public DbSet<customer_account> customer_account { get; set; }
        public DbSet<customer_profile> customer_profile { get; set; }
        public DbSet<AllCustomerAccount> AllCustomerAccounts { get; set; }
        public DbSet<ViewPhysicalStoreVouchers> PhysicalStoreVouchers { get; set; }
        public DbSet<viewallResolvedTickets> AllResolvedTickets { get; set; }
        public DbSet<ViewCustomerWallet> CustomerWallets { get; set; }
        public DbSet<AccountUsagePlanResult> AccountUsagePlanResults { get; set; }
        public DbSet<AccountPlandateResult> AccountPlandateResults { get; set; }
        public DbSet<Account_SMS_OffersResult> Account_SMS_OffersResults { get; set; }
        public DbSet<Account_SMS_OffersResult> AccountSMSOffers { get; set; }
        public DbSet<AccountPlanResult> AccountPlanResults { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            Console.WriteLine("OnConfiguring");
            optionsBuilder.ConfigureWarnings(warnings =>
                warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Map views
            modelBuilder.Entity<AllCustomerAccount>(entity =>
            {
                entity.HasNoKey(); // Indicate it's a view, not a table with primary key
                entity.ToView("allCustomerAccounts"); // Map the view to the model
            });

            modelBuilder.Entity<ViewPhysicalStoreVouchers>(entity =>
            {
                entity.HasNoKey(); // Specify that this is a view without a primary key
                entity.ToView("PhysicalStoreVouchers"); // Map it to the database view name
            });

            modelBuilder.Entity<viewallResolvedTickets>(entity =>
            {
                entity.HasNoKey(); // The view does not have a primary key
                entity.ToView("allResolvedTickets"); // The name of the view in the database
            });
            modelBuilder.Entity<ViewCustomerWallet>(entity =>
            {
                entity.HasNoKey(); // The view does not have a primary key
                entity.ToView("CustomerWallet"); // The name of the view in the database
            });
            // Map Account_Usage_Plan function results
            modelBuilder.Entity<AccountUsagePlanResult>(entity =>
            {
                entity.HasNoKey(); // Indicate that the result is not from a table
                entity.ToFunction("Account_Usage_Plan"); // Map to the SQL function
            });

            modelBuilder.Entity<AccountPlandateResult>(entity =>
            {
                entity.HasNoKey(); // Indicate that the result is not from a table
                entity.ToFunction("Account_Plan_date"); // Map to the SQL function
            });
            modelBuilder.Entity<Account_SMS_OffersResult>(entity =>
            {
                entity.HasNoKey(); // Indicate that the result is not from a table
                entity.ToFunction("Account_SMS_Offers"); // Map to the SQL function
            });
            modelBuilder.Entity<AccountPlanResult>(entity =>
            {
                entity.HasNoKey(); // Indicate that the result is not from a table
                entity.ToFunction("Account_Plan"); // Map to the SQL function
            });
        }

        // Method to query the Account_Usage_Plan function
        public async Task<List<AccountUsagePlanResult>> GetAccountUsagePlanAsync(string mobileNo, DateTime startDate)
        {
            var mobileNoParam = new SqlParameter("@mobile_num", mobileNo);
            var startDateParam = new SqlParameter("@start_date", startDate);
            if (startDate < new DateTime(1753, 1, 1) || startDate > new DateTime(9999, 12, 31))
            {
                throw new ArgumentOutOfRangeException("startDate", "The provided start date is out of range for SQL Server.");
            }
            // Correctly passing SQL parameters to the function
            return await AccountUsagePlanResults
                .FromSqlRaw("SELECT * FROM dbo.Account_Usage_Plan(@mobile_num, @start_date)", mobileNoParam, startDateParam)
                .ToListAsync();
        }
        public async Task<List<AccountPlandateResult>> GetAccountPlandateResultAsync(DateTime subDate, int planID)
        {
            var subDateParam = new SqlParameter("@sub_date", subDate);
            if (subDate < new DateTime(1753, 1, 1) || subDate > new DateTime(9999, 12, 31))
            {
                throw new ArgumentOutOfRangeException("subDate", "The provided start date is out of range for SQL Server.");
            }
            var planIDParam = new SqlParameter("@plan_id", planID);

            // Correctly passing SQL parameters to the function
            return await AccountPlandateResults
                .FromSqlRaw("SELECT * FROM dbo.Account_Plan_date(@sub_date, @plan_id)", subDateParam, planIDParam)
                .ToListAsync();
        }
        public async Task ExecuteBenefitsAccountProcedureAsync(string mobileNum, int planId)
        {
            var mobileNumParam = new SqlParameter("@mobile_num", mobileNum);
            var planIdParam = new SqlParameter("@plan_id", planId);

            await Database.ExecuteSqlRawAsync("EXEC Benefits_Account @mobile_num, @plan_id", mobileNumParam, planIdParam);
        }
        public async Task<List<Account_SMS_OffersResult>> GetAccountSMSOffersAsync(string mobileNum)
        {
            // Using FromSqlRaw for executing SQL functions directly
            var mobileNumParam = new SqlParameter("@mobile_num", mobileNum);

            return await AccountSMSOffers
                .FromSqlRaw("SELECT * FROM dbo.Account_SMS_Offers(@mobile_num)", mobileNumParam)
                .ToListAsync();
        }
        public async Task<List<AccountPlanResult>> GetAccountPlanResultsAsync()
        {
            // Call the stored procedure directly using raw SQL
            return await AccountPlanResults.FromSqlRaw("EXEC Account_Plan").ToListAsync();
        }

    }
}
