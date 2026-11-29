using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    FullName = "Sistem Yöneticisi",
                    Username = "admin",
                    Password = "1234",
                    Role = "Admin"
                }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "Elektronik", Description = "Bilgisayar, telefon ve aksesuarlar", IsActive = true },
                new Category { CategoryId = 2, Name = "Giyim", Description = "Erkek ve kadın giyim ürünleri", IsActive = true },
                new Category { CategoryId = 3, Name = "Ev & Yaşam", Description = "Mobilya ve dekorasyon ürünleri", IsActive = true }
            );

            var tarih = new DateTime(2026, 11, 30);

            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Name = "Rampage SMX-R44 Gaming Mouse", Description = "6400 DPI RGB LED ışıklı makrolu oyuncu faresi", Price = 790.00m, Stock = 25, ImageUrl = "/images/products/rampage-mouse.svg", IsActive = true, CreatedAt = tarih, CategoryId = 1 },
                new Product { ProductId = 2, Name = "Mekanik Oyuncu Klavyesi", Description = "Blue Switch RGB aydınlatmalı Türkçe Q klavye", Price = 1450.00m, Stock = 14, ImageUrl = "/images/products/klavye.svg", IsActive = true, CreatedAt = tarih, CategoryId = 1 },
                new Product { ProductId = 3, Name = "Oversize Pamuklu Sweatshirt", Description = "%100 pamuklu kışlık kapüşonlu sweatshirt", Price = 650.00m, Stock = 8, ImageUrl = "/images/products/sweatshirt.svg", IsActive = true, CreatedAt = tarih, CategoryId = 2 },
                new Product { ProductId = 4, Name = "Minimalist LED Masa Lambası", Description = "3 kademeli dokunmatik çalışma masası lambası", Price = 480.00m, Stock = 19, ImageUrl = "/images/products/lamba.svg", IsActive = true, CreatedAt = tarih, CategoryId = 3 },
                new Product { ProductId = 5, Name = "Kablosuz Bluetooth Kulaklık", Description = "Aktif gürültü engelleme özellikli kulak üstü kulaklık", Price = 1190.00m, Stock = 30, ImageUrl = "/images/products/kulaklik.svg", IsActive = true, CreatedAt = tarih, CategoryId = 1 },
                new Product { ProductId = 6, Name = "27 İnç 165Hz Gaming Monitör", Description = "1ms tepki süreli IPS panel oyuncu monitörü", Price = 5490.00m, Stock = 7, ImageUrl = "/images/products/monitor.svg", IsActive = true, CreatedAt = tarih, CategoryId = 1 },
                new Product { ProductId = 7, Name = "1080p Full HD Web Kamerası", Description = "Dahili çift mikrofonlu otomatik odaklamalı kamera", Price = 850.00m, Stock = 18, ImageUrl = "/images/products/webcam.svg", IsActive = true, CreatedAt = tarih, CategoryId = 1 },
                new Product { ProductId = 8, Name = "20.000 mAh Hızlı Şarj Powerbank", Description = "22.5W PD destekli dijital göstergeli taşınabilir şarj", Price = 720.00m, Stock = 40, ImageUrl = "/images/products/powerbank.svg", IsActive = true, CreatedAt = tarih, CategoryId = 1 },
                new Product { ProductId = 9, Name = "RGB Gaming Mousepad (90x40 cm)", Description = "Kaymaz kauçuk tabanlı dikişli XL oyuncu altlığı", Price = 340.00m, Stock = 35, ImageUrl = "/images/products/mousepad.svg", IsActive = true, CreatedAt = tarih, CategoryId = 1 },
                new Product { ProductId = 10, Name = "1TB NVMe M.2 SSD Disk", Description = "3500 MB/s okuma hızlı yüksek performanslı SSD", Price = 2350.00m, Stock = 12, ImageUrl = "/images/products/ssd.svg", IsActive = true, CreatedAt = tarih, CategoryId = 1 },
                new Product { ProductId = 11, Name = "Slim Fit Kot Pantolon", Description = "Esnek likralı koyu lacivert erkek jean pantolon", Price = 890.00m, Stock = 22, ImageUrl = "/images/products/pantolon.svg", IsActive = true, CreatedAt = tarih, CategoryId = 2 },
                new Product { ProductId = 12, Name = "Su Geçirmez Kışlık Şişme Mont", Description = "Rüzgar geçirmez yüksek yakalı dolgulu mont", Price = 1850.00m, Stock = 9, ImageUrl = "/images/products/mont.svg", IsActive = true, CreatedAt = tarih, CategoryId = 2 },
                new Product { ProductId = 13, Name = "Günlük Rahat Spor Ayakkabı", Description = "Hafif tabanlı nefes alabilen yürüyüş ayakkabısı", Price = 1690.00m, Stock = 15, ImageUrl = "/images/products/ayakkabi.svg", IsActive = true, CreatedAt = tarih, CategoryId = 2 },
                new Product { ProductId = 14, Name = "Basic %100 Pamuklu Tişört", Description = "Bisiklet yaka nefes alan penye günlük tişört", Price = 320.00m, Stock = 50, ImageUrl = "/images/products/tisort.svg", IsActive = true, CreatedAt = tarih, CategoryId = 2 },
                new Product { ProductId = 15, Name = "Klasik Yün Karışımlı Kazak", Description = "Soğuk havalara uygun sıcak tutan triko kazak", Price = 740.00m, Stock = 16, ImageUrl = "/images/products/kazak.svg", IsActive = true, CreatedAt = tarih, CategoryId = 2 },
                new Product { ProductId = 16, Name = "Ergonomik Fileli Çalışma Koltuğu", Description = "Bel destekli ayarlanabilir ofis ve bilgisayar koltuğu", Price = 3450.00m, Stock = 6, ImageUrl = "/images/products/koltuk.svg", IsActive = true, CreatedAt = tarih, CategoryId = 3 },
                new Product { ProductId = 17, Name = "Filtre Kahve Makinesi", Description = "1.25 litre cam hazneli sıcak tutma özellikli makine", Price = 1590.00m, Stock = 11, ImageUrl = "/images/products/kahve.svg", IsActive = true, CreatedAt = tarih, CategoryId = 3 },
                new Product { ProductId = 18, Name = "Çift Duvarlı Termos Kupa (500 ml)", Description = "Paslanmaz çelik 12 saat sıcak tutan sızdırmaz termos", Price = 390.00m, Stock = 28, ImageUrl = "/images/products/termos.svg", IsActive = true, CreatedAt = tarih, CategoryId = 3 },
                new Product { ProductId = 19, Name = "Dekoratif Ahşap Duvar Rafı", Description = "Metal askılı 3 raflı kitaplık ve aksesuar rafı", Price = 450.00m, Stock = 20, ImageUrl = "/images/products/raf.svg", IsActive = true, CreatedAt = tarih, CategoryId = 3 },
                new Product { ProductId = 20, Name = "Akıllı LED Şerit Aydınlatma (5m)", Description = "Uzaktan kumandalı 16 milyon renk RGB şerit LED", Price = 290.00m, Stock = 33, ImageUrl = "/images/products/serit-led.svg", IsActive = true, CreatedAt = tarih, CategoryId = 3 }
            );
        }
    }
}