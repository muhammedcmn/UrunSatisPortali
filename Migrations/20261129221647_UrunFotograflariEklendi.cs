using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UrunSatisPortali.Migrations
{
    /// <inheritdoc />
    public partial class UrunFotograflariEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "6400 DPI RGB LED ışıklı makrolu oyuncu faresi", "/images/products/rampage-mouse.svg", "Rampage SMX-R44 Gaming Mouse", 790.00m });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "CategoryId", "CreatedAt", "Description", "ImageUrl", "IsActive", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 2, 1, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Blue Switch RGB aydınlatmalı Türkçe Q klavye", "/images/products/klavye.svg", true, "Mekanik Oyuncu Klavyesi", 1450.00m, 14 },
                    { 3, 2, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "%100 pamuklu kışlık kapüşonlu sweatshirt", "/images/products/sweatshirt.svg", true, "Oversize Pamuklu Sweatshirt", 650.00m, 8 },
                    { 4, 3, new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "3 kademeli dokunmatik çalışma masası lambası", "/images/products/lamba.svg", false, "Minimalist LED Masa Lambası", 480.00m, 19 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description", "ImageUrl", "Name", "Price" },
                values: new object[] { new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Yüksek DPI hassasiyetli ergonomik oyuncu faresi", "https://via.placeholder.com/150?text=Mouse", "Kablosuz Oyuncu Mouse", 1250.00m });
        }
    }
}
