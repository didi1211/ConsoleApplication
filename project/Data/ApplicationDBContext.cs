using Microsoft.EntityFrameworkCore;
using project.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project.Data
{


    public class ApplicationDbContext : DbContext
    {
        // 6: Create DBContext(boiler plate code). Create options & connectionstring variables(boiler plate code).

        public DbSet<Shape> Shapes { get; set; }
        public DbSet<Calculator> CalculatorOperations { get; set; }
        public DbSet<Game> GameResults { get; set; }
        public DbSet<GameSummary> GameSummaries { get; set; }


        public ApplicationDbContext()
        {
            // en tom konstruktor behövs för att skapa migrations
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Denna behövs första gången man kör för att skapa databasen!
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=.;Database=project2;Trusted_Connection=True;TrustServerCertificate=true;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Shape>().HasData(
                new Shape { ShapeId = 1, Type = "Rektangel",  Area = 50, Perimeter = 30, CalculationDate = DateTime.Now },
                new Shape { ShapeId = 2, Type = "Romb", Area = 40, Perimeter = 20, CalculationDate = DateTime.Now },
                new Shape { ShapeId = 3, Type = "Parallellogram",  Area = 50, Perimeter = 30, CalculationDate = DateTime.Now },
                new Shape { ShapeId = 4, Type = "Triangel",  Area = 20, Perimeter = 18, CalculationDate = DateTime.Now }
            );
        }

    }

}
