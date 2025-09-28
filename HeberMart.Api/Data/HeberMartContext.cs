using System;
using System.Collections.Generic;
using HeberMart.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HeberMart.Api.Data;

public partial class HeberMartContext : DbContext
{
    public HeberMartContext(DbContextOptions<HeberMartContext> options)
        : base(options)
    {
    }

    public virtual DbSet<cash_register> cash_registers { get; set; }

    public virtual DbSet<employee> employees { get; set; }

    public virtual DbSet<inventory_adjustment> inventory_adjustments { get; set; }

    public virtual DbSet<item> items { get; set; }

    public virtual DbSet<purchase> purchases { get; set; }

    public virtual DbSet<purchase_item> purchase_items { get; set; }

    public virtual DbSet<sale> sales { get; set; }

    public virtual DbSet<sold_item> sold_items { get; set; }

    public virtual DbSet<tax_category> tax_categories { get; set; }

    public virtual DbSet<vendor> vendors { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<cash_register>(entity =>
        {
            entity.HasKey(e => e.cashreg_id).HasName("cash_register_pkey");
        });

        modelBuilder.Entity<employee>(entity =>
        {
            entity.HasKey(e => e.employee_id).HasName("employee_pkey");

            entity.Property(e => e.employee_id).HasDefaultValueSql("nextval('employee_employee_id_seq'::regclass)");
        });

        modelBuilder.Entity<inventory_adjustment>(entity =>
        {
            entity.HasKey(e => e.adjustment_id).HasName("inventory_adjustment_pkey");

            entity.Property(e => e.adjustment_id).HasDefaultValueSql("nextval('inventory_adjustment_adjustment_id_seq'::regclass)");

            entity.HasOne(d => d.skuNavigation).WithMany(p => p.inventory_adjustments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inventory_adjustment_sku_fkey");
        });

        modelBuilder.Entity<item>(entity =>
        {
            entity.HasKey(e => e.sku).HasName("item_pkey");

            entity.HasOne(d => d.tax_category).WithMany(p => p.items).HasConstraintName("item_tax_category_id_fkey");
        });

        modelBuilder.Entity<purchase>(entity =>
        {
            entity.HasKey(e => e.purchase_id).HasName("purchase_pkey");

            entity.HasOne(d => d.vendor).WithMany(p => p.purchases)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchase_vendor_id_fkey");
        });

        modelBuilder.Entity<purchase_item>(entity =>
        {
            entity.HasKey(e => e.purchase_item_id).HasName("purchase_item_pkey");

            entity.Property(e => e.purchase_item_id).HasDefaultValueSql("nextval('purchase_item_purchase_item_id_seq'::regclass)");

            entity.HasOne(d => d.purchase).WithMany(p => p.purchase_items).HasConstraintName("purchase_item_purchase_id_fkey");

            entity.HasOne(d => d.skuNavigation).WithMany(p => p.purchase_items)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchase_item_sku_fkey");
        });

        modelBuilder.Entity<sale>(entity =>
        {
            entity.HasKey(e => e.sale_id).HasName("sale_pkey");

            entity.Property(e => e.sale_id).HasDefaultValueSql("nextval('sale_sale_id_seq'::regclass)");

            entity.HasOne(d => d.cashreg).WithMany(p => p.sales)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sale_cashreg_id_fkey");

            entity.HasOne(d => d.employee).WithMany(p => p.sales).HasConstraintName("sale_employee_id_fkey");
        });

        modelBuilder.Entity<sold_item>(entity =>
        {
            entity.HasKey(e => e.sold_item_id).HasName("sold_item_pkey");

            entity.Property(e => e.sold_item_id).HasDefaultValueSql("nextval('sold_item_sold_item_id_seq'::regclass)");

            entity.HasOne(d => d.sale).WithMany(p => p.sold_items).HasConstraintName("sold_item_sale_id_fkey");

            entity.HasOne(d => d.skuNavigation).WithMany(p => p.sold_items)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sold_item_sku_fkey");
        });

        modelBuilder.Entity<tax_category>(entity =>
        {
            entity.HasKey(e => e.tax_category_id).HasName("tax_category_pkey");

            entity.Property(e => e.tax_category_id).HasDefaultValueSql("nextval('tax_category_tax_category_id_seq'::regclass)");
        });

        modelBuilder.Entity<vendor>(entity =>
        {
            entity.HasKey(e => e.vendor_id).HasName("vendor_pkey");

            entity.Property(e => e.vendor_id).HasDefaultValueSql("nextval('vendor_vendor_id_seq'::regclass)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
