using EF3Assm.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EF3Assm.DatabaseContext
{
    internal class CompanyDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=AirlineDate;Trusted_Connection=true;TrustServerCertificate=true");

        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());


            //1:1 arricFT->CARE

            modelBuilder.Entity<AirCraft>()
                .HasOne(E => E.Crew)
                .WithOne(E => E.CrewAirCraft)
                .HasForeignKey<Crew>(E => E.AirCraftId);

            //m:m
            modelBuilder.Entity<AirCraftRoute>()
                .HasKey(sc => new
                {
                    sc.RouteId,
                    sc.AirCraftId

                });





        }


        public DbSet<AirCraft> AirCraft { get; set; }
        public DbSet<Crew> Crew { get; set; } 
        public DbSet<Airline> airlines { get; set; }    

        public DbSet<Route> Route { get; set; }

        public DbSet<AirCraftRoute> AirCraftRoute { get; set; }

        public DbSet<Employee> Employee { get; set; }

        public DbSet <Transactions> Transactions { get; set; }






    }
}
