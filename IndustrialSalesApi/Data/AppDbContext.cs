using IndustrialSalesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace IndustrialSalesApi.Data
{
    public class AppDbContext : DbContext
    {
        private const string ConnectionString =
            "Server=localhost,1433;Database=IndustrialSalesDb;User Id=sa;Password=yf73jUSY8!Duh8;Encrypt=False;TrustServerCertificate=True";

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(ConnectionString);
            }
        }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Sale> Sales => Set<Sale>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Продукция
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Стальной лист 2мм", Article = "SL-2-01", Price = 1200m, Unit = "шт" },
                new Product { Id = 2, Name = "Стальной лист 5мм", Article = "SL-5-01", Price = 2300m, Unit = "шт" },
                new Product { Id = 3, Name = "Арматура A500 12мм", Article = "AR-12-01", Price = 780m, Unit = "м" },
                new Product { Id = 4, Name = "Труба профильная 40x40", Article = "TP-40-01", Price = 950m, Unit = "м" },
                new Product { Id = 5, Name = "Проволока вязальная 1.2мм", Article = "PR-12-01", Price = 65m, Unit = "кг" }
            );

            // Покупатели
            modelBuilder.Entity<Customer>().HasData(
                new Customer
                {
                    Id = 1,
                    Name = "ООО «МеталлСтрой»",
                    Inn = "7701234567",
                    City = "Москва",
                    ContactPerson = "Иванов И.И."
                },
                new Customer
                {
                    Id = 2,
                    Name = "ООО «СеверМонтаж»",
                    Inn = "7809876543",
                    City = "Санкт-Петербург",
                    ContactPerson = "Петров П.П."
                },
                new Customer
                {
                    Id = 3,
                    Name = "АО «ЮгСтройИнвест»",
                    Inn = "2304567890",
                    City = "Краснодар",
                    ContactPerson = "Сидоров С.С."
                },
                new Customer
                {
                    Id = 4,
                    Name = "ООО «РегионПроект»",
                    Inn = "5401230987",
                    City = "Новосибирск",
                    ContactPerson = "Кузнецова А.А."
                },
                new Customer
                {
                    Id = 5,
                    Name = "ООО «МостСталь»",
                    Inn = "5003456721",
                    City = "Подольск",
                    ContactPerson = "Орлов Д.Д."
                }
            );

            // Продажи (заказы)
            modelBuilder.Entity<Sale>().HasData(
                new Sale
                {
                    Id = 1,
                    OrderDate = new DateTime(2025, 1, 10),
                    ProductId = 1,
                    CustomerId = 1,
                    Quantity = 50,
                    TotalAmount = 50 * 1200m // 60000
                },
                new Sale
                {
                    Id = 2,
                    OrderDate = new DateTime(2025, 1, 15),
                    ProductId = 2,
                    CustomerId = 2,
                    Quantity = 20,
                    TotalAmount = 20 * 2300m // 46000
                },
                new Sale
                {
                    Id = 3,
                    OrderDate = new DateTime(2025, 2, 2),
                    ProductId = 3,
                    CustomerId = 3,
                    Quantity = 300,
                    TotalAmount = 300 * 780m // 234000
                },
                new Sale
                {
                    Id = 4,
                    OrderDate = new DateTime(2025, 2, 5),
                    ProductId = 4,
                    CustomerId = 1,
                    Quantity = 120,
                    TotalAmount = 120 * 950m // 114000
                },
                new Sale
                {
                    Id = 5,
                    OrderDate = new DateTime(2025, 2, 20),
                    ProductId = 5,
                    CustomerId = 4,
                    Quantity = 800,
                    TotalAmount = 800 * 65m // 52000
                },
                new Sale
                {
                    Id = 6,
                    OrderDate = new DateTime(2025, 3, 1),
                    ProductId = 2,
                    CustomerId = 5,
                    Quantity = 15,
                    TotalAmount = 15 * 2300m // 34500
                },
                new Sale
                {
                    Id = 7,
                    OrderDate = new DateTime(2025, 3, 5),
                    ProductId = 3,
                    CustomerId = 2,
                    Quantity = 500,
                    TotalAmount = 500 * 780m // 390000
                },
                new Sale
                {
                    Id = 8,
                    OrderDate = new DateTime(2025, 3, 10),
                    ProductId = 1,
                    CustomerId = 3,
                    Quantity = 70,
                    TotalAmount = 70 * 1200m // 84000
                }
            );
        }
    }
}
