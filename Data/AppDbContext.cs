using Microsoft.EntityFrameworkCore;
using WebStore.Models;

namespace WebStore.Data;

public class AppDbContext : DbContext
{
    public  AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
    public DbSet<Cliente> Clientes { get; set; }
}