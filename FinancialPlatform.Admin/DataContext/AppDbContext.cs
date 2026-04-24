using FinancialPlatform.Admin.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FinancialPlatform.Admin.Data;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace FinancialPlatform.Admin.DataContext
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

    }
}
