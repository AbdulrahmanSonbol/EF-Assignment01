using Assignment.ModleAirLine;
using Assignment.ModleITI;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.DatabaseContext
{
    internal class AilrLine : DbContext
    {

        #region OnConfiguring

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.; Database=AilrLine; Trusted_Connection=true; TrustServerCertificate=true");
        }

        #endregion

        #region Dbset

        public DbSet<Aircraft> Aircrafts { get; set; }

        public DbSet<AirLine> AirLines { get; set; }

        public DbSet<AirLine_Phone> AirLine_Phones { get; set; }

        public DbSet<Transaction> Transactions { get; set; }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Emp_Qualification> Emp_Qualifications { get; set; }

        public DbSet<Route> Routes { get; set; }

        public DbSet<Aircraft_Route> Aircraft_Routes { get; set; }

        #endregion

        #region OnModelCreating

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AirLine_Phone>()
                .HasKey(AP => new { AP.AL_id, AP.Phone });

            modelBuilder.Entity<Emp_Qualification>()
                .HasKey(EQ => new { EQ.Emp_id, EQ.Qualification });

            modelBuilder.Entity<Aircraft_Route>()
                .HasKey(AR => new { AR.AC_id, AR.Route_id });
        }

        #endregion

    }
}
