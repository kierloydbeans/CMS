using CMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        // Constructor that accepts DbContextOptions for Dependency Injection.
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // dbset for each entity to store in the database.
        public DbSet<User> Users { get; set; }
        public DbSet<ClearanceApplication> ClearanceApplications { get; set; }
        public DbSet<Faculty> Faculties { get; set; }

        public DbSet<Admin> Admins { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //base implementation first
            base.OnModelCreating(modelBuilder);

            //configure entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).IsRequired();

                entity.HasIndex(e => e.StudentNumber).IsUnique();
            });

            modelBuilder.Entity<ClearanceApplication>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.LastName).IsRequired();
                entity.Property(e => e.FirstName).IsRequired();

                entity.HasOne(a => a.User) 
                      .WithMany(u => u.ClearanceApplications) 
                      .HasForeignKey(a => a.StudentNumber) 
                      .HasPrincipalKey(u => u.StudentNumber); 
            });

            modelBuilder.Entity<Faculty>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).IsRequired();
                entity.Property(e => e.FirstName).IsRequired();
                entity.Property(e => e.LastName).IsRequired();
                entity.Property(e => e.Department).IsRequired();
            });
        }
    }
}
