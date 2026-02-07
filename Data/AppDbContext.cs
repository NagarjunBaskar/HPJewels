using HPJewels.Models;
using Microsoft.EntityFrameworkCore;
using HPJewels.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HPJewels.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }

        public DbSet<Bill> Bills { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;
          Database=HPJewelsDB;
          Trusted_Connection=True;
          TrustServerCertificate=True;");
        }
    }
}
