using DataGhala2.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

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
        public DbSet<Role> Rights { get; set; }
        //add a table to the database to hold the data retrieved by stored procedures
        public DbSet<MenuModel> MenuModels { get; set; }

        //public IList<Menu> GetMenus(int role_id)
        //{
        //    SqlParameter roleId = new SqlParameter("@role_id", role_id);
        //    return Menus.FromSqlRaw("EXECUTE get_menu @role_id", roleId).ToList();
        //}
    }
}
