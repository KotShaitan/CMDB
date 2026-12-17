using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CMDB.Migrations
{
    /// <inheritdoc />
    public partial class AddDeviceViews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DeviceViews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceViews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeviceViews_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ViewFields",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ViewFields", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DeviceViewFields",
                columns: table => new
                {
                    DeviceViewId = table.Column<int>(type: "integer", nullable: false),
                    ViewFieldId = table.Column<int>(type: "integer", nullable: false),
                    Position = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceViewFields", x => new { x.DeviceViewId, x.ViewFieldId });
                    table.ForeignKey(
                        name: "FK_DeviceViewFields_DeviceViews_DeviceViewId",
                        column: x => x.DeviceViewId,
                        principalTable: "DeviceViews",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DeviceViewFields_ViewFields_ViewFieldId",
                        column: x => x.ViewFieldId,
                        principalTable: "ViewFields",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "ViewFields",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Id" },
                    { 2, "DeviceType" },
                    { 3, "DeviceModel" },
                    { 4, "OperatingSystem" },
                    { 5, "Status" },
                    { 6, "Company" },
                    { 7, "SerialNumber" },
                    { 8, "Hostname" },
                    { 9, "IPAddress" },
                    { 10, "DomainName" },
                    { 11, "Percent" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_DeviceViewFields_ViewFieldId",
                table: "DeviceViewFields",
                column: "ViewFieldId");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceViews_UserId",
                table: "DeviceViews",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ViewFields_Name",
                table: "ViewFields",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DeviceViewFields");

            migrationBuilder.DropTable(
                name: "DeviceViews");

            migrationBuilder.DropTable(
                name: "ViewFields");
        }
    }
}
