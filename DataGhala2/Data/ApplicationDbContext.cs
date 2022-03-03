using DataGhala2.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
<<<<<<< HEAD
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
=======
using Microsoft.EntityFrameworkCore;
>>>>>>> dataghalaproj2

namespace DataGhala2.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }
        public DbSet<Subject> Subject { get; set; }
        public DbSet<Menu> Menus { get; set; }
        public DbSet<AccessMenu> AccessMenus { get; set; }
<<<<<<< HEAD
        public DbSet<Role> Rights { get; set; }
        //add a table to the database to hold the data retrieved by stored procedures
        public DbSet<MenuModel> MenuModels { get; set; }
=======
        public DbSet<Right> Rights { get; set; }

        //add a table to the database to hold the data retrieved by stored procedures

        //public virtual DbSet<MenuMain> MainMenus { get; set; }
        //public virtual DbSet<SubMenuModel> SubMenus { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.Entity<MenuTab>()
        //        .Property(e => e.MenuName)
        //        .IsUnicode(false)
        //        .MapToStoredProcedures();

        //    base.OnModelCreating(modelBuilder)
        //}
        //public virtual DbSet<MenuTab> MenuTabs { get; set; }
>>>>>>> dataghalaproj2

        //public IList<Menu> GetMenus(int role_id)
        //{
        //    SqlParameter roleId = new SqlParameter("@role_id", role_id);
        //    return Menus.FromSqlRaw("EXECUTE get_menu @role_id", roleId).ToList();
        //}
    }
}
