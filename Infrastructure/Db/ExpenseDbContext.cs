using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Db
{
	internal class ExpenseDbContext : DbContext
	{
		public ExpenseDbContext(DbContextOptions<ExpenseDbContext> options) : base(options) { }

		public DbSet<User> Users { get; set; }
		public DbSet<Expense> Expenses { get; set; }
		public DbSet<Category> Categories { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			modelBuilder.Entity<User>()
				.HasMany(u => u.Expenses)
				.WithOne(e => e.User)
				.HasForeignKey(e => e.UserId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<User>()
				.HasMany(u => u.Categories)
				.WithOne(c => c.User)
				.HasForeignKey(c => c.UserId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<User>()
				.HasIndex(u => u.UserName)
				.IsUnique();

			modelBuilder.Entity<Expense>()
				.HasOne(e => e.Category)
				.WithMany(c => c.Expenses)
				.HasForeignKey(e => e.CategoryId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Expense>()
				.Property(e => e.Amount)
				.HasColumnType("decimal(18,2)");
		}
	}
}