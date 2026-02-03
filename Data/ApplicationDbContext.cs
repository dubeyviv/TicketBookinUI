using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TicketBookinUI.Models;

namespace TicketBookinUI.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Gener> Gener{ get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<CartDetails> CastDetails { get; set; }
        public DbSet<Order> Oreder { get; set; }
        public DbSet<OrderDetail> OrderDetail { get; set; }
        public DbSet<OrderStatus> OrderStatus { get; set; }
        public DbSet<ShoppingCart> ShoppingCart{ get; set; }

    }
    
}
