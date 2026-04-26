using Core.Enums;
using Core.Models;
using Microsoft.EntityFrameworkCore;
//using Org.BouncyCastle.Crypto.Generators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Data
{
	public class StoreDBContext:DbContext
	{
		public StoreDBContext(DbContextOptions<StoreDBContext> options) : base(options)
		{
		}
		public DbSet<User> Users { get; set; }
		public DbSet<Product> Products { get; set; }
		public DbSet<PurchaseInvoice> Purchasements { get; set; }
	    public DbSet<SalesInvoice> Sales { get; set; }
		public DbSet<PurchaseItem> PurchaseItems { get; set; }
		public DbSet<SalesItem> SalesItems { get; set; }
		protected override void OnModelCreating(ModelBuilder builder)
		{
			base.OnModelCreating(builder);

			//User
			builder.Entity<User>(e =>
			{
				e.HasKey(e => e.Id);
				e.Property(e => e.Username).IsRequired().HasMaxLength(50);
				e.Property(e => e.PasswordHash).IsRequired();
				e.Property(e => e.Role).HasConversion<string>();
				e.HasIndex(v=>v.Username).IsUnique();
			});

			//Product
			builder.Entity<Product>(e =>
			{
				e.HasKey(e=>e.Id);
				e.Property(e => e.Name).IsRequired().HasMaxLength(100);
				e.Property(e => e.SellPrice).HasColumnType("decimal(18,2)");
				e.Property(e => e.Category).HasConversion<string>();
			});
			
			//PurchaseInvoice
			builder.Entity<PurchaseInvoice>(e =>
			{
				e.HasKey(x => x.Id);
				e.Property(x => x.InvoiceNumber).IsRequired().HasMaxLength(20);
				e.Property(x => x.TotalCost).HasColumnType("decimal(18,2)");
				e.HasIndex(x => x.InvoiceNumber).IsUnique();
				e.HasMany(h=>h.Items)
				.WithOne(m=>m.PurchaseInvoice)
				.HasForeignKey(m=>m.PurchaseInvoiceId)
				.OnDelete(DeleteBehavior.Cascade);
			});

			//PurchaseItem
			builder.Entity<PurchaseItem>(e =>
			{
				e.HasKey(x => x.Id);
				e.Property(x => x.UnitCost).HasColumnType("decimal(18,2)");
				e.Ignore(x => x.TotalCost);   
				e.HasOne(x => x.Product)
				 .WithMany(x => x.PurchaseItems)
				 .HasForeignKey(x => x.ProductId)
				 .OnDelete(DeleteBehavior.Restrict);
			});

			//SalesInvoice
			builder.Entity<SalesInvoice>(e =>
			{
				e.HasKey(x => x.Id);
				e.Property(x => x.InvoiceNumber).IsRequired().HasMaxLength(20);
				e.Property(x => x.DiscountPercent).HasColumnType("decimal(5,2)");
				e.Property(x => x.DiscountAmount).HasColumnType("decimal(18,2)");
				e.Property(x => x.Subtotal).HasColumnType("decimal(18,2)");
				e.Property(x => x.Total).HasColumnType("decimal(18,2)");
				e.HasIndex(x => x.InvoiceNumber).IsUnique();
				e.HasOne(x => x.User)
				 .WithMany(x => x.SalesInvoices)
				 .HasForeignKey(x => x.UserId)
				 .OnDelete(DeleteBehavior.Restrict);
				e.HasMany(x => x.Items)
				 .WithOne(x => x.SalesInvoice)
				 .HasForeignKey(x => x.SalesInvoiceId)
				 .OnDelete(DeleteBehavior.Cascade);
			});

			//SalesItem
			builder.Entity<SalesItem>(e =>
			{
				e.HasKey(x => x.Id);
				e.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
				e.Ignore(x => x.TotalPrice);
				e.HasOne(x => x.Product)
				 .WithMany(x => x.SalesItems)
				 .HasForeignKey(x => x.ProductId)
				 .OnDelete(DeleteBehavior.Restrict);
			});

			//هنسجل حساب للمدير والمساعد هنا  
			_ = builder.Entity<User>().HasData(new User
			{
				Id = 1,
				Username = "Amro",
				PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
				Role = UserRole.Admin,
				IsActive = true
			});

			_ = builder.Entity<User>().HasData(new User
			{
				Id = 2,
				Username = "Assistant",
				PasswordHash = BCrypt.Net.BCrypt.HashPassword("asist123"),
				Role = UserRole.Assistant,
				IsActive =true
			});

		}
	}
}
