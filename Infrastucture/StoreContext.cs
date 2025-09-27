using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastucture;

public class StoreContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().Property(x => x.Price).HasColumnType("decimal(18,2)");
        base.OnModelCreating(modelBuilder);
    }

}

