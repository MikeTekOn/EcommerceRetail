using EcommerceRetail.Model;
using Microsoft.EntityFrameworkCore;

namespace EcommerceRetail;

public class AppContextDb:DbContext
{
    public AppContextDb(DbContextOptions options) : base(options)
    {
    }
    
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Favorite> Favorites { get; set; }
    public DbSet<ItemCar> ItemCars { get; set; }
    public DbSet<ShoppingCar> ShippingCars { get; set; }
    public DbSet<CustomerOrder> CustomerOrders { get; set; }
    public DbSet<Shipment> Shipments { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
}