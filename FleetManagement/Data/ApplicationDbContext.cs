
//using FleetManagement.Models.Entities;
//using Microsoft.EntityFrameworkCore;
//using System.Collections.Generic;
//using System.Reflection.Emit;

//namespace FleetManagement.Data
//{
//    public class ApplicationDbContext : DbContext
//    {
//        public ApplicationDbContext(DbContextOptions options) : base(options) { }

//        public DbSet<Customer> Customers => Set<Customer>();
//        public DbSet<Driver> Drivers => Set<Driver>();
//        public DbSet<Manager> Managers => Set<Manager>();
//        public DbSet<Admin> Admins => Set<Admin>();

//        protected override void OnModelCreating(ModelBuilder modelBuilder)
//        {
//            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
//            base.OnModelCreating(modelBuilder);
//        }
//    }
//}
