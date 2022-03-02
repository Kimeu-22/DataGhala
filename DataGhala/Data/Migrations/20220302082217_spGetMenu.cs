using Microsoft.EntityFrameworkCore.Migrations;

namespace DataGhala2.Data.Migrations
{
    public partial class spGetMenu : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
			string procedure = @"CREATE PROCEDURE spGetMenu
								(
									@role_id numeric(18, 0),
									@type varchar(10) = 'main',
									@main_menu varchar(20) = ''
								)
								AS


								if @type = 'main'
									begin
										SELECT m.MenuOrder, m.MainMenuName, m.MenuIcon
										FROM dbo.Menus m
										INNER JOIN AccessMenus am ON am.MainMenuName = m.MainMenuName
										INNER JOIN Rights r ON r.Id = am.RoleId
										WHERE am.CanAccess = 1
										AND am.RoleId = @role_id
										ORDER BY am.MenuOrder ASC;
										end
								else if @type = 'sub'
									begin
										SELECT am.SubMenuOrder,am.SubMenuName, am.PageUrl, am.CanAccess
										FROM dbo.AccessMenus am
										WHERE am.RoleId = @role_id
										AND am.MainMenuName = @main_menu
										AND am.SubMenuName <> ''
										AND am.CanAccess = 1
										ORDER BY am.SubMenuOrder ASC;

										end
								else if @type = 'page_url'
									begin
										SELECT am.PageUrl, am.CanAccess
										FROM dbo.AccessMenus am
										WHERE am.MainMenuName = @main_menu
										AND am.RoleId = @role_id;

										end";
			migrationBuilder.Sql(procedure);
									}

        protected override void Down(MigrationBuilder migrationBuilder)
        {
			string procedure = @"Drop procedure spGetMenu";
			migrationBuilder.Sql(procedure);
        }
    }
}
