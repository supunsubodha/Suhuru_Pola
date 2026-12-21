using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Backend.Models;
namespace Backend.Data
{
	public class ApplicationDbContext : IdentityDbContext<User>
	{
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Bid> Bids => Set<Bid>();
		public DbSet<Order> Orders => Set<Order>();
		public DbSet<Feedback> Feedbacks => Set<Feedback>();
		public DbSet<Complain> Complains => Set<Complain>();
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
		{
		}
	}
}