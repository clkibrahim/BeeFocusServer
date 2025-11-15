using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BeeFocus.Subjects.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Subjects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Category = table.Column<int>(type: "integer", nullable: false),
                    Fields = table.Column<string>(type: "text", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subjects", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Subjects",
                columns: new[] { "Id", "Category", "CreatedAtUtc", "Fields", "Name" },
                values: new object[,]
                {
                    { new Guid("057131fd-d694-40be-ac83-c5e20a9bb5ab"), 0, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6526), "Sayisal,EsitAgirlik,Sozel,Dil", "Biyoloji" },
                    { new Guid("1c1abd94-712d-4ce0-a0ed-98221de86e32"), 1, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6754), "Sozel", "Felsefe Grubu" },
                    { new Guid("1e19140d-d792-476c-9edd-3ad790c88523"), 0, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6226), "Sayisal,EsitAgirlik,Sozel,Dil", "Türkçe" },
                    { new Guid("206012b3-0895-4e30-b375-cbbb25226c5b"), 0, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6502), "Sayisal,EsitAgirlik,Sozel,Dil", "Kimya" },
                    { new Guid("2cb1c929-2888-4513-9b38-d5b39d5c9782"), 2, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6841), "Dil", "Rusça" },
                    { new Guid("507acd52-2f1e-4c21-8f6a-8c8e75d0107e"), 1, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6669), "EsitAgirlik,Sozel", "Tarih-1" },
                    { new Guid("51950bd9-97bd-47dc-856f-6c11f425d1a0"), 1, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6645), "EsitAgirlik,Sozel", "Türk Dili ve Edebiyatı" },
                    { new Guid("55385cd1-c67d-4287-9057-fa64bbd00e62"), 1, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6551), "Sayisal,EsitAgirlik", "Matematik" },
                    { new Guid("758be53f-cb99-49f6-ab83-04fef019af9d"), 1, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6602), "Sayisal", "Kimya" },
                    { new Guid("7985fdb6-c8b0-4f2a-a54d-6fe97c4c1806"), 1, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6626), "Sayisal", "Biyoloji" },
                    { new Guid("825750e5-e629-4060-8a3a-97aa26e6b2c8"), 0, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6473), "Sayisal,EsitAgirlik,Sozel,Dil", "Fizik" },
                    { new Guid("8dd8fd96-8a02-4b60-9bc5-6d804e87b967"), 2, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6797), "Dil", "Almanca" },
                    { new Guid("977a58e6-69ca-4660-9554-5a4b34ca0b23"), 1, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6778), "Sozel", "Din Kültürü ve Ahlak Bilgisi" },
                    { new Guid("9a83e189-844a-4ded-ac52-15802c0aa37e"), 2, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6880), "Dil", "Fransızca" },
                    { new Guid("9e6f2115-8bf9-4339-ba0c-66b8fdb30248"), 1, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6688), "EsitAgirlik,Sozel", "Coğrafya-1" },
                    { new Guid("abfdc546-42b0-4923-ba4b-875a2d88e185"), 0, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6364), "Sayisal,EsitAgirlik,Sozel,Dil", "Tarih" },
                    { new Guid("b3977c8a-457e-4e4f-ae68-fdc6962197f6"), 1, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6712), "Sozel", "Tarih-2" },
                    { new Guid("b822aafb-3a55-4072-a85f-9e368b50dc8a"), 2, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6861), "Dil", "Arapça" },
                    { new Guid("b8562d5d-2bb0-4609-a69b-6c409cc5e3c2"), 0, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6392), "Sayisal,EsitAgirlik,Sozel,Dil", "Coğrafya" },
                    { new Guid("c2d90388-0faf-47ca-8eb3-a8505c655103"), 0, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6416), "Sayisal,EsitAgirlik,Sozel,Dil", "Felsefe" },
                    { new Guid("c371d1a4-2353-4792-b0c7-7e2a9e82dfdc"), 0, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6449), "Sayisal,EsitAgirlik,Sozel,Dil", "Din Kültürü ve Ahlak Bilgisi" },
                    { new Guid("de7fb502-0496-4467-91e7-baa85b6da4d4"), 0, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6335), "Sayisal,EsitAgirlik,Sozel,Dil", "Matematik" },
                    { new Guid("e822bfc7-6e6a-41e0-9427-4dbb02ac7869"), 1, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6574), "Sayisal", "Fizik" },
                    { new Guid("f440b245-dcef-4c25-a5b8-5a8286a13104"), 1, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6735), "Sozel", "Coğrafya-2" },
                    { new Guid("f8f1b512-b3b2-4e8b-ab22-0299948952c6"), 2, new DateTime(2025, 11, 15, 17, 55, 19, 260, DateTimeKind.Utc).AddTicks(6817), "Dil", "İngilizce" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Subjects");
        }
    }
}
