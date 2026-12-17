using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMDB.Migrations
{
    /// <inheritdoc />
    public partial class UniqueDeviceViewNamePerUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DeviceViews_UserId",
                table: "DeviceViews");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceViews_UserId_Name",
                table: "DeviceViews",
                columns: new[] { "UserId", "Name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DeviceViews_UserId_Name",
                table: "DeviceViews");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceViews_UserId",
                table: "DeviceViews",
                column: "UserId");
        }
    }
}
