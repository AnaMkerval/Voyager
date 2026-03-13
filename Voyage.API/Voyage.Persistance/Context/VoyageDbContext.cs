using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Voyager.Domain.Entity;



namespace Voyager.Persistance.Context
{
    public class VoyageDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Trip> Trips => Set<Trip>();
        public DbSet<TripPlannedCategory> TripPlannedCategories => Set<TripPlannedCategory>();
        public DbSet<TripExpense> TripExpenses => Set<TripExpense>();
        public VoyageDbContext(DbContextOptions<VoyageDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(VoyageDbContext).Assembly);

        }
    }
    }
        
