using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BeeFocus.Subjects.Migrations
{
    /// <inheritdoc />
    public partial class ConvertCategoryToString : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("057131fd-d694-40be-ac83-c5e20a9bb5ab"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("1c1abd94-712d-4ce0-a0ed-98221de86e32"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("1e19140d-d792-476c-9edd-3ad790c88523"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("206012b3-0895-4e30-b375-cbbb25226c5b"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("2cb1c929-2888-4513-9b38-d5b39d5c9782"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("507acd52-2f1e-4c21-8f6a-8c8e75d0107e"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("51950bd9-97bd-47dc-856f-6c11f425d1a0"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("55385cd1-c67d-4287-9057-fa64bbd00e62"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("758be53f-cb99-49f6-ab83-04fef019af9d"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("7985fdb6-c8b0-4f2a-a54d-6fe97c4c1806"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("825750e5-e629-4060-8a3a-97aa26e6b2c8"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("8dd8fd96-8a02-4b60-9bc5-6d804e87b967"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("977a58e6-69ca-4660-9554-5a4b34ca0b23"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("9a83e189-844a-4ded-ac52-15802c0aa37e"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("9e6f2115-8bf9-4339-ba0c-66b8fdb30248"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("abfdc546-42b0-4923-ba4b-875a2d88e185"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("b3977c8a-457e-4e4f-ae68-fdc6962197f6"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("b822aafb-3a55-4072-a85f-9e368b50dc8a"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("b8562d5d-2bb0-4609-a69b-6c409cc5e3c2"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("c2d90388-0faf-47ca-8eb3-a8505c655103"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("c371d1a4-2353-4792-b0c7-7e2a9e82dfdc"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("de7fb502-0496-4467-91e7-baa85b6da4d4"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("e822bfc7-6e6a-41e0-9427-4dbb02ac7869"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("f440b245-dcef-4c25-a5b8-5a8286a13104"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("f8f1b512-b3b2-4e8b-ab22-0299948952c6"));

            migrationBuilder.AlterColumn<string>(
                name: "Category",
                table: "Subjects",
                type: "text",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.InsertData(
                table: "Subjects",
                columns: new[] { "Id", "Category", "CreatedAtUtc", "Fields", "Name" },
                values: new object[,]
                {
                    { new Guid("0b5c3034-2728-4c0b-8b5f-837b70128305"), "TYT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(7919), "Sayisal,EsitAgirlik,Sozel,Dil", "Matematik" },
                    { new Guid("0c505b92-7298-4b36-ae7b-c2a513c21157"), "YDT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(8367), "Dil", "Almanca" },
                    { new Guid("12143f13-d5bd-4a35-aabf-1d37f76c87a5"), "AYT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(8279), "Sozel", "Tarih-2" },
                    { new Guid("1679bd43-d1f8-4407-b763-a33870cfb015"), "TYT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(8050), "Sayisal,EsitAgirlik,Sozel,Dil", "Fizik" },
                    { new Guid("1d10bcb4-5220-4f03-9bef-6be305c11706"), "AYT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(8302), "Sozel", "Coğrafya-2" },
                    { new Guid("1e54927b-5905-4cf8-b60b-7368c4a1a7b4"), "AYT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(8169), "Sayisal", "Kimya" },
                    { new Guid("281bbcda-1c02-47c0-b0f9-f20bed88ed2b"), "YDT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(8429), "Dil", "Arapça" },
                    { new Guid("31661791-7042-4d66-a8a2-ea7370f66d05"), "AYT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(8140), "Sayisal", "Fizik" },
                    { new Guid("344697f4-11c2-416b-9d83-c0f6dff646f6"), "TYT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(8093), "Sayisal,EsitAgirlik,Sozel,Dil", "Biyoloji" },
                    { new Guid("36bf8b45-b867-4999-af83-acee2d56c311"), "AYT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(8121), "Sayisal,EsitAgirlik", "Matematik" },
                    { new Guid("3aee311d-9054-473b-a488-3f85ee99f8a7"), "YDT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(8410), "Dil", "Rusça" },
                    { new Guid("3c4c904b-8c11-467e-94db-9b3d9cf71c69"), "TYT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(8078), "Sayisal,EsitAgirlik,Sozel,Dil", "Kimya" },
                    { new Guid("4974e106-1a65-4b09-a6b9-c7d7f6e6eb72"), "AYT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(8193), "Sayisal", "Biyoloji" },
                    { new Guid("4acf033c-eae9-40b5-b3b3-a40d5d3daeca"), "TYT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(7998), "Sayisal,EsitAgirlik,Sozel,Dil", "Felsefe" },
                    { new Guid("6afc6d74-8955-4e2e-aa00-3151a76ae76c"), "TYT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(7971), "Sayisal,EsitAgirlik,Sozel,Dil", "Coğrafya" },
                    { new Guid("6cfc56f1-f2af-48e9-a502-b9d7c36abb50"), "TYT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(7857), "Sayisal,EsitAgirlik,Sozel,Dil", "Türkçe" },
                    { new Guid("7e68a695-5757-47f6-964e-43349f9a4e15"), "YDT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(8386), "Dil", "İngilizce" },
                    { new Guid("acc25328-bb33-460d-a9fd-cbeaea58db64"), "AYT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(8260), "EsitAgirlik,Sozel", "Coğrafya-1" },
                    { new Guid("c4c5ef13-539a-4ae9-8e30-2feb4d5baffe"), "TYT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(8026), "Sayisal,EsitAgirlik,Sozel,Dil", "Din Kültürü ve Ahlak Bilgisi" },
                    { new Guid("cb844e15-efce-4bb6-bc8f-4ab6374fa2ff"), "TYT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(7947), "Sayisal,EsitAgirlik,Sozel,Dil", "Tarih" },
                    { new Guid("cde6d9f9-ecdd-4a5b-81a7-a6711b34fe66"), "AYT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(8325), "Sozel", "Felsefe Grubu" },
                    { new Guid("cecb3238-244b-4314-8ec0-6d7db6000090"), "AYT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(8236), "EsitAgirlik,Sozel", "Tarih-1" },
                    { new Guid("d312f670-157f-42e5-8a9b-e528a730dfc3"), "AYT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(8344), "Sozel", "Din Kültürü ve Ahlak Bilgisi" },
                    { new Guid("ea663caf-aaee-49d5-9c4a-15894a7b0e61"), "YDT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(8448), "Dil", "Fransızca" },
                    { new Guid("fead6899-ef71-4e63-b1f1-b1ac369dbcb5"), "AYT", new DateTime(2025, 11, 15, 17, 58, 29, 830, DateTimeKind.Utc).AddTicks(8212), "EsitAgirlik,Sozel", "Türk Dili ve Edebiyatı" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("0b5c3034-2728-4c0b-8b5f-837b70128305"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("0c505b92-7298-4b36-ae7b-c2a513c21157"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("12143f13-d5bd-4a35-aabf-1d37f76c87a5"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("1679bd43-d1f8-4407-b763-a33870cfb015"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("1d10bcb4-5220-4f03-9bef-6be305c11706"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("1e54927b-5905-4cf8-b60b-7368c4a1a7b4"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("281bbcda-1c02-47c0-b0f9-f20bed88ed2b"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("31661791-7042-4d66-a8a2-ea7370f66d05"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("344697f4-11c2-416b-9d83-c0f6dff646f6"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("36bf8b45-b867-4999-af83-acee2d56c311"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("3aee311d-9054-473b-a488-3f85ee99f8a7"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("3c4c904b-8c11-467e-94db-9b3d9cf71c69"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("4974e106-1a65-4b09-a6b9-c7d7f6e6eb72"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("4acf033c-eae9-40b5-b3b3-a40d5d3daeca"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("6afc6d74-8955-4e2e-aa00-3151a76ae76c"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("6cfc56f1-f2af-48e9-a502-b9d7c36abb50"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("7e68a695-5757-47f6-964e-43349f9a4e15"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("acc25328-bb33-460d-a9fd-cbeaea58db64"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("c4c5ef13-539a-4ae9-8e30-2feb4d5baffe"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("cb844e15-efce-4bb6-bc8f-4ab6374fa2ff"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("cde6d9f9-ecdd-4a5b-81a7-a6711b34fe66"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("cecb3238-244b-4314-8ec0-6d7db6000090"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("d312f670-157f-42e5-8a9b-e528a730dfc3"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("ea663caf-aaee-49d5-9c4a-15894a7b0e61"));

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: new Guid("fead6899-ef71-4e63-b1f1-b1ac369dbcb5"));

            migrationBuilder.AlterColumn<int>(
                name: "Category",
                table: "Subjects",
                type: "integer",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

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
    }
}
