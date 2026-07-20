using Microsoft.EntityFrameworkCore;
using Repository.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Data
{
    public class HomeBankingDbContext : DbContext
    {
        public HomeBankingDbContext(DbContextOptions<HomeBankingDbContext>options) : base(options)
        {
            
        }

        public DbSet<Account>Account { get; set; }
        public DbSet<Email> Email { get; set; }
        public DbSet<OfficialDocument> OfficialDocument { get; set; }
        public DbSet<Phone> Phone{ get; set; }
        public DbSet<ResidentialAddress> ResidentialAddress { get; set; }
        public DbSet<Transaction> Transaction { get; set; }
        public DbSet<User> User { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.ReceiverAccount)
                .WithMany(a => a.ReceivedTransactions)
                .HasForeignKey(t => t.ReceiverAccountId);

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.SenderAccount)
                .WithMany(a => a.SentTransactions)
                .HasForeignKey(t => t.SenderAccountId);
        }
    }
}
