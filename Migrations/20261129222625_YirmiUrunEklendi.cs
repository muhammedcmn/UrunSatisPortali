using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UrunSatisPortali.Migrations
{
    /// <inheritdoc />
    public partial class YirmiUrunEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                column: "IsActive",
                value: true);

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "CategoryId", "CreatedAt", "Description", "ImageUrl", "IsActive", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 5, 1, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aktif gürültü engelleme özellikli kulak üstü kulaklık", "/images/products/kulaklik.svg", true, "Kablosuz Bluetooth Kulaklık", 1190.00m, 30 },
                    { 6, 1, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "1ms tepki süreli IPS panel oyuncu monitörü", "/images/products/monitor.svg", true, "27 İnç 165Hz Gaming Monitör", 5490.00m, 7 },
                    { 7, 1, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dahili çift mikrofonlu otomatik odaklamalı kamera", "/images/products/webcam.svg", true, "1080p Full HD Web Kamerası", 850.00m, 18 },
                    { 8, 1, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "22.5W PD destekli dijital göstergeli taşınabilir şarj", "/images/products/powerbank.svg", true, "20.000 mAh Hızlı Şarj Powerbank", 720.00m, 40 },
                    { 9, 1, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kaymaz kauçuk tabanlı dikişli XL oyuncu altlığı", "/images/products/mousepad.svg", true, "RGB Gaming Mousepad (90x40 cm)", 340.00m, 35 },
                    { 10, 1, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "3500 MB/s okuma hızlı yüksek performanslı SSD", "/images/products/ssd.svg", true, "1TB NVMe M.2 SSD Disk", 2350.00m, 12 },
                    { 11, 2, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Esnek likralı koyu lacivert erkek jean pantolon", "/images/products/pantolon.svg", true, "Slim Fit Kot Pantolon", 890.00m, 22 },
                    { 12, 2, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rüzgar geçirmez yüksek yakalı dolgulu mont", "/images/products/mont.svg", true, "Su Geçirmez Kışlık Şişme Mont", 1850.00m, 9 },
                    { 13, 2, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hafif tabanlı nefes alabilen yürüyüş ayakkabısı", "/images/products/ayakkabi.svg", true, "Günlük Rahat Spor Ayakkabı", 1690.00m, 15 },
                    { 14, 2, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bisiklet yaka nefes alan penye günlük tişört", "/images/products/tisort.svg", true, "Basic %100 Pamuklu Tişört", 320.00m, 50 },
                    { 15, 2, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Soğuk havalara uygun sıcak tutan triko kazak", "/images/products/kazak.svg", true, "Klasik Yün Karışımlı Kazak", 740.00m, 16 },
                    { 16, 3, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bel destekli ayarlanabilir ofis ve bilgisayar koltuğu", "/images/products/koltuk.svg", true, "Ergonomik Fileli Çalışma Koltuğu", 3450.00m, 6 },
                    { 17, 3, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "1.25 litre cam hazneli sıcak tutma özellikli makine", "/images/products/kahve.svg", true, "Filtre Kahve Makinesi", 1590.00m, 11 },
                    { 18, 3, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paslanmaz çelik 12 saat sıcak tutan sızdırmaz termos", "/images/products/termos.svg", true, "Çift Duvarlı Termos Kupa (500 ml)", 390.00m, 28 },
                    { 19, 3, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Metal askılı 3 raflı kitaplık ve aksesuar rafı", "/images/products/raf.svg", true, "Dekoratif Ahşap Duvar Rafı", 450.00m, 20 },
                    { 20, 3, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Uzaktan kumandalı 16 milyon renk RGB şerit LED", "/images/products/serit-led.svg", true, "Akıllı LED Şerit Aydınlatma (5m)", 290.00m, 33 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                column: "IsActive",
                value: false);
        }
    }
}
