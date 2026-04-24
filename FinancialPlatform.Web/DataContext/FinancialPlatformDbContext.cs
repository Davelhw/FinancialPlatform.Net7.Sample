using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FinancialPlatform.Web.Data;

namespace FinancialPlatform.Web.DataContext
{
    public class FinancialPlatformDbContext : IdentityDbContext<ApplicationUser>
    {
        public FinancialPlatformDbContext()
        {
        }

        public FinancialPlatformDbContext(DbContextOptions<FinancialPlatformDbContext> options)
            : base(options)
        {
        }
    }
}
