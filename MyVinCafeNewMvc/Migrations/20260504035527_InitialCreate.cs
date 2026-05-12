using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyVinCafeNewMvc.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AlatCafe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NamaAlat = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Deskripsi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tersedia = table.Column<int>(type: "int", nullable: false),
                    Gambar = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlatCafe", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BahanCafe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NamaBahan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ButuhStok = table.Column<int>(type: "int", nullable: false),
                    Stok = table.Column<int>(type: "int", nullable: false),
                    Kategori = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Gambar = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BahanCafe", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MenuCafe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NamaMenu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Harga = table.Column<double>(type: "float", nullable: false),
                    Deskripsi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Gambar = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Kategori = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuCafe", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrderCafe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NamaPemesan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsMember = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    TotalHargaAsli = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Diskon = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalBayar = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TanggalOrder = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StatusPesanan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UangDiterima = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Kembalian = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderCafe", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NamaLengkap = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserIsEmployee = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetailCafe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    MenuId = table.Column<int>(type: "int", nullable: false),
                    NamaMenu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HargaSatuan = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Kuantitas = table.Column<int>(type: "int", nullable: false),
                    SubTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetailCafe", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderDetailCafe_OrderCafe_OrderId",
                        column: x => x.OrderId,
                        principalTable: "OrderCafe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "NamaLengkap", "Password", "Role", "UserIsEmployee", "Username" },
                values: new object[] { 1, "admin@myvincafe.com", "Administrator MyVinCafe", "admin123", "Admin", true, "admin-vindi" });

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetailCafe_OrderId",
                table: "OrderDetailCafe",
                column: "OrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AlatCafe");

            migrationBuilder.DropTable(
                name: "BahanCafe");

            migrationBuilder.DropTable(
                name: "MenuCafe");

            migrationBuilder.DropTable(
                name: "OrderDetailCafe");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "OrderCafe");
        }
    }
}
