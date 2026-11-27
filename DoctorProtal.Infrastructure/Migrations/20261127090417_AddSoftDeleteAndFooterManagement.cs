using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoctorPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSoftDeleteAndFooterManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FooterAddressLines_Footers_FooterId",
                table: "FooterAddressLines");

            migrationBuilder.DropForeignKey(
                name: "FK_FooterServices_Footers_FooterId",
                table: "FooterServices");

            migrationBuilder.DropForeignKey(
                name: "FK_FooterSocials_Footers_FooterId",
                table: "FooterSocials");

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                table: "Users",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeletedByUserId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "Users",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Admin");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "SiteBanners",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeletedByUserId",
                table: "SiteBanners",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "Services",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeletedByUserId",
                table: "Services",
                type: "int",
                nullable: true);

            // Services.Description is not tracked by any previous migration, so it
            // is created when missing and made nullable when present. No data is lost.
            migrationBuilder.Sql(@"
IF COL_LENGTH('dbo.Services', 'Description') IS NULL
    ALTER TABLE [Services] ADD [Description] nvarchar(max) NULL;
ELSE
    ALTER TABLE [Services] ALTER COLUMN [Description] nvarchar(max) NULL;
");
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Services",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "GalleryImages",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeletedByUserId",
                table: "GalleryImages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "FooterSocials",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeletedByUserId",
                table: "FooterSocials",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "FooterServices",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeletedByUserId",
                table: "FooterServices",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Mobile",
                table: "Footers",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Landline",
                table: "Footers",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Copyright",
                table: "Footers",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "AddressTitle",
                table: "Footers",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "Footers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeletedByUserId",
                table: "Footers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Footers",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Footers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPublished",
                table: "Footers",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "LogoUrl",
                table: "Footers",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "FooterAddressLines",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeletedByUserId",
                table: "FooterAddressLines",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "EyeCareTips",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeletedByUserId",
                table: "EyeCareTips",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "DoctorProfiles",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeletedByUserId",
                table: "DoctorProfiles",
                type: "int",
                nullable: true);

            // DoctorProfiles.ImageUrl is not tracked by any previous migration.
            migrationBuilder.Sql(@"
IF COL_LENGTH('dbo.DoctorProfiles', 'ImageUrl') IS NULL
    ALTER TABLE [DoctorProfiles] ADD [ImageUrl] nvarchar(max) NOT NULL
        CONSTRAINT [DF_DoctorProfiles_ImageUrl] DEFAULT '';
");

            // Blogs.BodyText is not tracked by any previous migration.
            migrationBuilder.Sql(@"
IF COL_LENGTH('dbo.Blogs', 'BodyText') IS NULL
    ALTER TABLE [Blogs] ADD [BodyText] nvarchar(max) NOT NULL
        CONSTRAINT [DF_Blogs_BodyText] DEFAULT '';
");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "Blogs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeletedByUserId",
                table: "Blogs",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "FooterLinks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FooterId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Group = table.Column<int>(type: "int", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FooterLinks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FooterLinks_Footers_FooterId",
                        column: x => x.FooterId,
                        principalTable: "Footers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserName",
                table: "Users",
                column: "UserName",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_FooterLinks_FooterId_Group_SortOrder",
                table: "FooterLinks",
                columns: new[] { "FooterId", "Group", "SortOrder" });

            migrationBuilder.AddForeignKey(
                name: "FK_FooterAddressLines_Footers_FooterId",
                table: "FooterAddressLines",
                column: "FooterId",
                principalTable: "Footers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FooterServices_Footers_FooterId",
                table: "FooterServices",
                column: "FooterId",
                principalTable: "Footers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FooterSocials_Footers_FooterId",
                table: "FooterSocials",
                column: "FooterId",
                principalTable: "Footers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FooterAddressLines_Footers_FooterId",
                table: "FooterAddressLines");

            migrationBuilder.DropForeignKey(
                name: "FK_FooterServices_Footers_FooterId",
                table: "FooterServices");

            migrationBuilder.DropForeignKey(
                name: "FK_FooterSocials_Footers_FooterId",
                table: "FooterSocials");

            migrationBuilder.DropTable(
                name: "FooterLinks");

            migrationBuilder.DropIndex(
                name: "IX_Users_UserName",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "SiteBanners");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "SiteBanners");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Services");

            // BodyText / ImageUrl / Description are intentionally not dropped on
            // rollback so existing content is never destroyed.

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "GalleryImages");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "GalleryImages");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "FooterSocials");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "FooterSocials");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "FooterServices");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "FooterServices");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "Footers");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "Footers");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Footers");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Footers");

            migrationBuilder.DropColumn(
                name: "IsPublished",
                table: "Footers");

            migrationBuilder.DropColumn(
                name: "LogoUrl",
                table: "Footers");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "FooterAddressLines");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "FooterAddressLines");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "EyeCareTips");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "EyeCareTips");

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "DoctorProfiles");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "DoctorProfiles");

            // DoctorProfiles.ImageUrl and Blogs.BodyText are intentionally not dropped.

            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "Blogs");

            migrationBuilder.DropColumn(
                name: "DeletedByUserId",
                table: "Blogs");

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Mobile",
                table: "Footers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Landline",
                table: "Footers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Copyright",
                table: "Footers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AddressTitle",
                table: "Footers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_FooterAddressLines_Footers_FooterId",
                table: "FooterAddressLines",
                column: "FooterId",
                principalTable: "Footers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FooterServices_Footers_FooterId",
                table: "FooterServices",
                column: "FooterId",
                principalTable: "Footers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FooterSocials_Footers_FooterId",
                table: "FooterSocials",
                column: "FooterId",
                principalTable: "Footers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
