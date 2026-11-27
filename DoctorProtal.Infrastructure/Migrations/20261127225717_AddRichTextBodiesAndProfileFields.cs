using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoctorPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRichTextBodiesAndProfileFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Guarded DDL: the deployed database already contains some of these
            // columns (the live API returns them), while older/local databases do
            // not. Each statement is a no-op when the target state already exists,
            // so the same migration is safe to apply in both situations.
            migrationBuilder.Sql("""
                IF COL_LENGTH('dbo.EyeCareTips', 'BodyText') IS NULL
                    ALTER TABLE [EyeCareTips] ADD [BodyText] nvarchar(max) NULL;

                IF COL_LENGTH('dbo.DoctorProfiles', 'Specialty') IS NULL
                    ALTER TABLE [DoctorProfiles] ADD [Specialty] nvarchar(200) NULL;

                IF COL_LENGTH('dbo.DoctorProfiles', 'Education') IS NULL
                    ALTER TABLE [DoctorProfiles] ADD [Education] nvarchar(200) NULL;

                IF COL_LENGTH('dbo.DoctorProfiles', 'Services') IS NULL
                    ALTER TABLE [DoctorProfiles] ADD [Services] nvarchar(500) NULL;

                IF EXISTS (
                    SELECT 1
                    FROM sys.columns c
                    JOIN sys.types t ON c.user_type_id = t.user_type_id
                    WHERE c.object_id = OBJECT_ID('dbo.DoctorProfiles')
                      AND c.name = 'FullName'
                      AND t.name = 'nvarchar'
                      AND c.max_length <> 300)
                    ALTER TABLE [DoctorProfiles] ALTER COLUMN [FullName] nvarchar(150) NOT NULL;

                IF EXISTS (
                    SELECT 1
                    FROM sys.columns c
                    JOIN sys.types t ON c.user_type_id = t.user_type_id
                    WHERE c.object_id = OBJECT_ID('dbo.DoctorProfiles')
                      AND c.name = 'ClinicInfo'
                      AND t.name = 'nvarchar'
                      AND c.max_length <> -1)
                    ALTER TABLE [DoctorProfiles] ALTER COLUMN [ClinicInfo] nvarchar(max) NOT NULL;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BodyText",
                table: "EyeCareTips");

            migrationBuilder.DropColumn(
                name: "Education",
                table: "DoctorProfiles");

            migrationBuilder.DropColumn(
                name: "Services",
                table: "DoctorProfiles");

            migrationBuilder.DropColumn(
                name: "Specialty",
                table: "DoctorProfiles");

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "DoctorProfiles",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "ClinicInfo",
                table: "DoctorProfiles",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
