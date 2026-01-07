using GPCompany.Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GPCompany.Finance.Infra.Persistence
{
    public class EFContext : DbContext
    {
        public EFContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //USER ENTITY CONFIGURATION
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasIndex(e => e.Email)
                      .IsUnique();

                entity.HasIndex(e => e.UserName)
                      .IsUnique();

                entity.Property(e => e.Email)
                      .IsRequired();

                entity.Property(e => e.UserName)
                      .IsRequired();
            });
        }

    }
}
