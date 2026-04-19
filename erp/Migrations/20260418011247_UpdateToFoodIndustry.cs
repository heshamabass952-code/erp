using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace erp.Migrations
{
    /// <inheritdoc />
    public partial class UpdateToFoodIndustry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Address", "Email", "EnabledServices", "IsEmailVerified", "Name", "Password", "Phone", "VerificationCode", "VerificationToken" },
                values: new object[,]
                {
                    { 1, "شارع التحرير، القاهرة", "amana@example.com", "All", true, "سوبر ماركت الأمانة", null, "01012345678", null, null },
                    { 2, "وسط البلد، الإسكندرية", "east@example.com", "All", true, "مطاعم مأكولات الشرق", null, "01122334455", null, null }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, "أرز بسمتي (1 كجم)", 85m, 500 },
                    { 2, "زيت عباد الشمس (1 لتر)", 75m, 300 },
                    { 3, "مكرونة إيطالي (500 جم)", 15m, 1000 },
                    { 4, "علبة تونة قطعة واحدة", 45m, 200 },
                    { 5, "سكر أبيض فاخر (1 كجم)", 35m, 50 }
                });

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "Id", "Name", "Phone" },
                values: new object[,]
                {
                    { 1, "شركة الوادي للصناعات الغذائية", "01234567890" },
                    { 2, "مجموعة النيل للاستيراد والتصدير", "01555667788" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
