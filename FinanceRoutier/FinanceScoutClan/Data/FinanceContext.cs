using FinanceScoutClan.Models.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceScoutClan.Data
{
    public class FinanceContext : DbContext
    {
        public FinanceContext(DbContextOptions<FinanceContext> options) :base(options) {}
            
            public  DbSet<User> Users { get; set; }
            public DbSet<Transactions> Roles { get; set; }
            public DbSet<Clan> Clans { get; set; }
            public DbSet<Transactions> Transactions { get; set; }
            public DbSet<CategorieFinance> CategoriesFinance { get; set; }
            public DbSet<Projet> Projets { get; set; }
    }
}
