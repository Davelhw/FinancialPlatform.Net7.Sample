using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using FinancialPlatform.Core.Models;
using FinancialPlatform.Core.UserModels;

namespace FinancialPlatform.Core.Helpers
{
    //: DbContext
    public class DataContext : IdentityDbContext<PaymentUserModel>
    {
        //public DbSet<User> Users { get; set; }
        public DbSet<PaymentUserModel> PaymentUsers { get; set; }

        private readonly IConfiguration Configuration;

        public DataContext(DbContextOptions<DataContext> options, IConfiguration configuration) : base(options)
        {
            Configuration = configuration;
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Customize the ASP.NET Identity model and override the defaults if needed.
            // For example, you can rename the ASP.NET Identity table names and more.
            // Add your customizations after calling base.OnModelCreating(builder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // in memory database used for simplicity, change to a real db for production applications
            options.UseSqlServer(Configuration.GetConnectionString("FinancialPlatformDb"));
            
        }
    }
}
