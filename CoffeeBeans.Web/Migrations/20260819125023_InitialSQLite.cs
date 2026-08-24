using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CoffeeBeans.Web.Migrations
{
    /// <inheritdoc />
    public partial class InitialSQLite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    DisplayOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "DailySequences",
                columns: table => new
                {
                    DailySequenceId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BusinessDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    LastOrderNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    IsClosed = table.Column<bool>(type: "INTEGER", nullable: false),
                    ClosedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailySequences", x => x.DailySequenceId);
                });

            migrationBuilder.CreateTable(
                name: "Tables",
                columns: table => new
                {
                    TableId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TableNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tables", x => x.TableId);
                });

            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Price = table.Column<double>(type: "decimal(10,2)", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: true),
                    ColorCode = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    IsAvailable = table.Column<bool>(type: "INTEGER", nullable: false),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.ItemId);
                    table.ForeignKey(
                        name: "FK_Items_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    InvoiceNumber = table.Column<string>(type: "TEXT", nullable: false),
                    DailyOrderNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    TableId = table.Column<int>(type: "INTEGER", nullable: true),
                    DailySequenceId = table.Column<int>(type: "INTEGER", nullable: true),
                    SubTotal = table.Column<double>(type: "decimal(10,2)", nullable: false),
                    ServiceAmount = table.Column<double>(type: "decimal(10,2)", nullable: false),
                    GrandTotal = table.Column<double>(type: "decimal(10,2)", nullable: false),
                    PaidAmount = table.Column<double>(type: "decimal(10,2)", nullable: false),
                    RemainingAmount = table.Column<double>(type: "decimal(10,2)", nullable: false),
                    PaymentStatus = table.Column<int>(type: "INTEGER", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_DailySequences_DailySequenceId",
                        column: x => x.DailySequenceId,
                        principalTable: "DailySequences",
                        principalColumn: "DailySequenceId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Tables_TableId",
                        column: x => x.TableId,
                        principalTable: "Tables",
                        principalColumn: "TableId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    OrderItemId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    UnitPrice = table.Column<double>(type: "decimal(10,2)", nullable: false),
                    LineTotal = table.Column<double>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.OrderItemId);
                    table.ForeignKey(
                        name: "FK_OrderItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "DisplayOrder", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, 1, true, "مشروبات ساخنة" },
                    { 2, 2, true, "قهوة باردة" },
                    { 3, 3, true, "ميلك شيك" },
                    { 4, 4, true, "مشروبات باردة" },
                    { 5, 5, true, "سموذي" },
                    { 6, 6, true, "حلويات" },
                    { 7, 7, true, "وافل" },
                    { 8, 8, true, "بان كيك" },
                    { 9, 9, true, "عصائر طازة" }
                });

            migrationBuilder.InsertData(
                table: "Tables",
                columns: new[] { "TableId", "Status", "TableNumber" },
                values: new object[,]
                {
                    { 1, 0, 1 },
                    { 2, 0, 2 },
                    { 3, 0, 3 },
                    { 4, 0, 4 },
                    { 5, 0, 5 },
                    { 6, 0, 6 },
                    { 7, 0, 7 },
                    { 8, 0, 8 },
                    { 9, 0, 9 },
                    { 10, 0, 10 }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "ItemId", "CategoryId", "ColorCode", "ImageUrl", "IsAvailable", "Name", "Price" },
                values: new object[,]
                {
                    { 1, 1, "#6b4a2f", null, true, "اسبريسو دبل", 50.0 },
                    { 2, 1, "#6b4a2f", null, true, "اسبريسو سنجل", 40.0 },
                    { 3, 1, "#6b4a2f", null, true, "لونجو", 45.0 },
                    { 4, 1, "#6b4a2f", null, true, "ميكاتو", 45.0 },
                    { 5, 1, "#6b4a2f", null, true, "افوجاتو", 50.0 },
                    { 6, 1, "#6b4a2f", null, true, "كابتشينو", 60.0 },
                    { 7, 1, "#6b4a2f", null, true, "لاتيه", 60.0 },
                    { 8, 1, "#6b4a2f", null, true, "فلات وايت", 50.0 },
                    { 9, 1, "#6b4a2f", null, true, "كورتادو", 50.0 },
                    { 10, 1, "#6b4a2f", null, true, "هوت موكا", 60.0 },
                    { 11, 1, "#6b4a2f", null, true, "ماتشا لاتيه", 70.0 },
                    { 12, 1, "#6b4a2f", null, true, "قهوة تركي", 30.0 },
                    { 13, 1, "#6b4a2f", null, true, "قهوة بندق", 40.0 },
                    { 14, 1, "#6b4a2f", null, true, "قهوة فرنساوي", 50.0 },
                    { 15, 1, "#6b4a2f", null, true, "قهوة نوتيلا", 40.0 },
                    { 16, 1, "#6b4a2f", null, true, "هوت شوكلت", 15.0 },
                    { 17, 1, "#6b4a2f", null, true, "سحلب", 20.0 },
                    { 18, 1, "#6b4a2f", null, true, "شاي", 40.0 },
                    { 19, 1, "#6b4a2f", null, true, "اعشاب", 45.0 },
                    { 20, 2, "#4a7c8c", null, true, "ايس لاتيه", 70.0 },
                    { 21, 2, "#4a7c8c", null, true, "ايس كراميل ميكاتو", 75.0 },
                    { 22, 2, "#4a7c8c", null, true, "ايس سبانيش لاتيه", 85.0 },
                    { 23, 2, "#4a7c8c", null, true, "ايس وايت موكا", 80.0 },
                    { 24, 2, "#4a7c8c", null, true, "ايس موكا", 80.0 },
                    { 25, 2, "#4a7c8c", null, true, "فراتشينو كراميل", 90.0 },
                    { 26, 2, "#4a7c8c", null, true, "فراتشينو فانيليا", 90.0 },
                    { 27, 2, "#4a7c8c", null, true, "فراتشينو بندق", 90.0 },
                    { 28, 2, "#4a7c8c", null, true, "فرابيه كراميل", 70.0 },
                    { 29, 2, "#4a7c8c", null, true, "فرابيه فانيليا", 70.0 },
                    { 30, 2, "#4a7c8c", null, true, "فرابيه بندق", 70.0 },
                    { 31, 2, "#4a7c8c", null, true, "موكا فرابيه", 70.0 },
                    { 32, 2, "#4a7c8c", null, true, "ايس دبل شيكن وايت موكا", 90.0 },
                    { 33, 2, "#4a7c8c", null, true, "ايس ماتشا فانيليا", 90.0 },
                    { 34, 2, "#4a7c8c", null, true, "ايس ماتشا بينك", 90.0 },
                    { 35, 3, "#a9713f", null, true, "ميلك شيك اوريو", 80.0 },
                    { 36, 3, "#a9713f", null, true, "ميلك شيك لوتس", 80.0 },
                    { 37, 3, "#a9713f", null, true, "ميلك شيك بستاشيو", 90.0 },
                    { 38, 3, "#a9713f", null, true, "ميلك شيك شوكلت", 70.0 },
                    { 39, 3, "#a9713f", null, true, "ميلك شيك كاجو", 80.0 },
                    { 40, 3, "#a9713f", null, true, "ميلك شيك فراولة", 70.0 },
                    { 41, 3, "#a9713f", null, true, "ميلك شيك بلوبيري", 70.0 },
                    { 42, 3, "#a9713f", null, true, "ميلك شيك خوخ", 70.0 },
                    { 43, 3, "#a9713f", null, true, "ميلك شيك كيوي", 70.0 },
                    { 44, 3, "#a9713f", null, true, "ميلك شيك اناناس", 70.0 },
                    { 45, 3, "#a9713f", null, true, "ميلك شيك باشون", 70.0 },
                    { 46, 4, "#4f9b6a", null, true, "موخيتو فراولة", 60.0 },
                    { 47, 4, "#4f9b6a", null, true, "موخيتو بلوبيري", 60.0 },
                    { 48, 4, "#4f9b6a", null, true, "موخيتو اناناس", 60.0 },
                    { 49, 4, "#4f9b6a", null, true, "موخيتو خوخ", 60.0 },
                    { 50, 4, "#4f9b6a", null, true, "موخيتو كيوي", 60.0 },
                    { 51, 4, "#4f9b6a", null, true, "موخيتو تفاح", 60.0 },
                    { 52, 4, "#4f9b6a", null, true, "بلو باشون", 60.0 },
                    { 53, 4, "#4f9b6a", null, true, "ميكس تويست", 65.0 },
                    { 54, 4, "#4f9b6a", null, true, "ميكس فيوري", 100.0 },
                    { 55, 4, "#4f9b6a", null, true, "ميكس ريدبول", 65.0 },
                    { 56, 4, "#4f9b6a", null, true, "صن شاين", 60.0 },
                    { 57, 5, "#d17a9e", null, true, "سموزي بلوبيري", 60.0 },
                    { 58, 5, "#d17a9e", null, true, "سموزي فراولة", 60.0 },
                    { 59, 5, "#d17a9e", null, true, "سموزي مانجا", 60.0 },
                    { 60, 5, "#d17a9e", null, true, "سموزي بطيخ", 60.0 },
                    { 61, 5, "#d17a9e", null, true, "سموزي مانجا كيوي", 60.0 },
                    { 62, 5, "#d17a9e", null, true, "سموزي اناناس", 60.0 },
                    { 63, 5, "#d17a9e", null, true, "سموزي خوخ", 60.0 },
                    { 64, 5, "#d17a9e", null, true, "سموزي تفاح", 60.0 },
                    { 65, 5, "#d17a9e", null, true, "سموزي لمون نعناع", 60.0 },
                    { 66, 5, "#d17a9e", null, true, "سموزي بينا كولادا", 60.0 },
                    { 67, 6, "#8a6a4f", null, true, "مولتن كيك", 75.0 },
                    { 68, 6, "#8a6a4f", null, true, "مولتن كيك اوريو", 85.0 },
                    { 69, 6, "#8a6a4f", null, true, "مادنسا (اوريو-فواكه)", 60.0 },
                    { 70, 6, "#8a6a4f", null, true, "تشيز كيك نوتيلا", 70.0 },
                    { 71, 6, "#8a6a4f", null, true, "تشيز كيك لوتس", 75.0 },
                    { 72, 6, "#8a6a4f", null, true, "تشيز كيك بستاشيو", 80.0 },
                    { 73, 6, "#8a6a4f", null, true, "كرواسو رول", 65.0 },
                    { 74, 6, "#8a6a4f", null, true, "دانيش", 50.0 },
                    { 75, 6, "#8a6a4f", null, true, "كريم برولي", 65.0 },
                    { 76, 6, "#8a6a4f", null, true, "دونتس", 50.0 },
                    { 77, 6, "#8a6a4f", null, true, "سيناموون نوتيلا", 70.0 },
                    { 78, 6, "#8a6a4f", null, true, "سيناموون لوتس", 80.0 },
                    { 79, 6, "#8a6a4f", null, true, "تراميسيو", 65.0 },
                    { 80, 6, "#8a6a4f", null, true, "شوكلت كيك", 70.0 },
                    { 81, 6, "#8a6a4f", null, true, "نوتيلا كيك", 70.0 },
                    { 82, 6, "#8a6a4f", null, true, "كوكيز كيك", 80.0 },
                    { 83, 6, "#8a6a4f", null, true, "كوكيز ميني", 30.0 },
                    { 84, 6, "#8a6a4f", null, true, "كيندر كيك", 70.0 },
                    { 85, 6, "#8a6a4f", null, true, "الهبة كيك", 90.0 },
                    { 86, 6, "#8a6a4f", null, true, "ديسباسيتو نوتيلا", 80.0 },
                    { 87, 6, "#8a6a4f", null, true, "ديسباسيتو لوتس", 85.0 },
                    { 88, 6, "#8a6a4f", null, true, "قشطوطة نوتيلا", 80.0 },
                    { 89, 6, "#8a6a4f", null, true, "سان سباستيان نوتيلا", 90.0 },
                    { 90, 6, "#8a6a4f", null, true, "سان سباستيان لوتس", 90.0 },
                    { 91, 6, "#8a6a4f", null, true, "بستاشيو سان سباستيان", 90.0 },
                    { 92, 7, "#c98a5e", null, true, "وافل نوتيلا كبير", 75.0 },
                    { 93, 7, "#c98a5e", null, true, "وافل نوتيلا صغير", 40.0 },
                    { 94, 7, "#c98a5e", null, true, "وافل لوتس كبير", 80.0 },
                    { 95, 7, "#c98a5e", null, true, "وافل لوتس صغير", 45.0 },
                    { 96, 7, "#c98a5e", null, true, "وافل بستاشيو كبير", 100.0 },
                    { 97, 7, "#c98a5e", null, true, "وافل بستاشيو صغير", 55.0 },
                    { 98, 7, "#c98a5e", null, true, "وافل فواكه كبير", 90.0 },
                    { 99, 7, "#c98a5e", null, true, "وافل فواكه صغير", 50.0 },
                    { 100, 7, "#c98a5e", null, true, "وافل اوريو كبير", 100.0 },
                    { 101, 7, "#c98a5e", null, true, "وافل اوريو صغير", 55.0 },
                    { 102, 7, "#c98a5e", null, true, "وافل كيت كات", 85.0 },
                    { 103, 7, "#c98a5e", null, true, "وافل سنيكرز", 95.0 },
                    { 104, 7, "#c98a5e", null, true, "وافل ايس كريم كبير", 95.0 },
                    { 105, 7, "#c98a5e", null, true, "وافل ايس كريم صغير", 55.0 },
                    { 106, 7, "#c98a5e", null, true, "وافل نوتيلا-لوتس كبير", 90.0 },
                    { 107, 7, "#c98a5e", null, true, "وافل نوتيلا-لوتس صغير", 50.0 },
                    { 108, 7, "#c98a5e", null, true, "وافل نوتيلا-بستاشيو كبير", 90.0 },
                    { 109, 7, "#c98a5e", null, true, "وافل نوتيلا-بستاشيو صغير", 50.0 },
                    { 110, 7, "#c98a5e", null, true, "فتة وافل اوريو كبير", 90.0 },
                    { 111, 7, "#c98a5e", null, true, "فتة وافل اوريو صغير", 50.0 },
                    { 112, 7, "#c98a5e", null, true, "فتة وافل لوتس كبير", 90.0 },
                    { 113, 7, "#c98a5e", null, true, "فتة وافل لوتس صغير", 50.0 },
                    { 114, 8, "#b08050", null, true, "بان كيك 10 قطع", 50.0 },
                    { 115, 8, "#b08050", null, true, "بان كيك 20 قطعة", 90.0 },
                    { 116, 8, "#b08050", null, true, "بان كيك 30 قطعة", 130.0 },
                    { 117, 9, "#e0a72e", null, true, "مانجا", 60.0 },
                    { 118, 9, "#e0a72e", null, true, "فراولة", 60.0 },
                    { 119, 9, "#e0a72e", null, true, "جوافة", 60.0 },
                    { 120, 9, "#e0a72e", null, true, "بلح", 60.0 },
                    { 121, 9, "#e0a72e", null, true, "كيوي", 70.0 },
                    { 122, 9, "#e0a72e", null, true, "ليمون", 35.0 },
                    { 123, 9, "#e0a72e", null, true, "ليمون نعناع", 40.0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Items_CategoryId",
                table: "Items",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ItemId",
                table: "OrderItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_DailySequenceId",
                table: "Orders",
                column: "DailySequenceId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_InvoiceNumber",
                table: "Orders",
                column: "InvoiceNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_TableId",
                table: "Orders",
                column: "TableId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Items");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "DailySequences");

            migrationBuilder.DropTable(
                name: "Tables");
        }
    }
}
