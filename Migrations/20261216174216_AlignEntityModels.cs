using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMDB.Migrations
{
    /// <inheritdoc />
    public partial class AlignEntityModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM "Employees" WHERE "Email" IS NULL OR "PhoneNumber" IS NULL) THEN
                        RAISE EXCEPTION 'Employees contain NULL Email or PhoneNumber. Fill in these values before applying the migration.';
                    END IF;
                END $$;
                """);

            migrationBuilder.AddColumn<string>(
                name: "Version",
                table: "Software",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Architecture",
                table: "OperatingSystems",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Core",
                table: "OperatingSystems",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Version",
                table: "OperatingSystems",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "Employees",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Employees",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IPAddress",
                table: "Devices",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Hostname",
                table: "Devices",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "DomainName",
                table: "Devices",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM "Devices" WHERE "IPAddress" IS NULL OR "Hostname" IS NULL OR "DomainName" IS NULL) THEN
                        RAISE EXCEPTION 'Devices contain NULL network fields. Fill in these values before rolling back the migration.';
                    END IF;
                END $$;
                """);

            migrationBuilder.DropColumn(
                name: "Version",
                table: "Software");

            migrationBuilder.DropColumn(
                name: "Architecture",
                table: "OperatingSystems");

            migrationBuilder.DropColumn(
                name: "Core",
                table: "OperatingSystems");

            migrationBuilder.DropColumn(
                name: "Version",
                table: "OperatingSystems");

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "Employees",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Employees",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "IPAddress",
                table: "Devices",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Hostname",
                table: "Devices",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DomainName",
                table: "Devices",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);
        }
    }
}
