using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace DataGhala2.Data.Migrations
{
    public partial class Initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccessMenus",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(nullable: false),
                    MainMenuName = table.Column<string>(maxLength: 50, nullable: true),
                    SubMenuName = table.Column<string>(maxLength: 50, nullable: true),
                    PageUrl = table.Column<string>(maxLength: 100, nullable: true),
                    CanAccess = table.Column<bool>(nullable: false),
                    MenuOrder = table.Column<int>(nullable: false),
                    SubMenuOrder = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccessMenus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Menus",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PageUrl = table.Column<string>(maxLength: 100, nullable: true),
                    MenuIcon = table.Column<string>(maxLength: 30, nullable: true),
                    MainMenuName = table.Column<string>(maxLength: 50, nullable: true),
                    SubMenuName = table.Column<string>(maxLength: 50, nullable: true),
                    SubMenuOrder = table.Column<int>(nullable: true),
                    MenuType = table.Column<string>(maxLength: 20, nullable: true),
                    MenuOrder = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Menus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rights",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(maxLength: 50, nullable: true),
                    RoleType = table.Column<string>(maxLength: 20, nullable: true),
                    Remarks = table.Column<string>(maxLength: 250, nullable: true),
                    IsSysAdmin = table.Column<bool>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rights", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Subject",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UniqueId = table.Column<string>(nullable: false),
                    SubjectName = table.Column<string>(nullable: false),
                    NatureOfTransaction = table.Column<string>(nullable: false),
                    Author = table.Column<string>(nullable: false),
                    Publisher = table.Column<string>(nullable: false),
                    PublicationDetails = table.Column<string>(nullable: false),
                    Source = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subject", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccessMenus");

            migrationBuilder.DropTable(
                name: "Menus");

            migrationBuilder.DropTable(
                name: "Rights");

            migrationBuilder.DropTable(
                name: "Subject");
        }
    }
}
