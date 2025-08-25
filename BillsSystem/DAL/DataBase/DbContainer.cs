using BillsSystem.DAL.Entities;
using Microsoft.EntityFrameworkCore;


namespace BillsSystem.DAL.DataBase
{
    public class DbContainer : DbContext
    {
        public DbSet<Company> companies { get; set; }
        public DbSet<Typee> typees { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<SalesInvoice> SalesInvoices { get; set; }
        



        public DbContainer(DbContextOptions<DbContainer> option) : base(option)
        {

        }
    }
}
