using DataGhala2.Data;
using DataGhala2.Models;
using Microsoft.AspNetCore.Mvc;
<<<<<<< HEAD:DataGhala2/Controllers/HomeController.cs
using Microsoft.EntityFrameworkCore;
=======
<<<<<<< Updated upstream:DataGhala/Controllers/HomeController.cs
=======
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
>>>>>>> Stashed changes:DataGhala2/Controllers/HomeController.cs
>>>>>>> dataghalaproj2:DataGhala/Controllers/HomeController.cs
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

<<<<<<< HEAD:DataGhala2/Controllers/HomeController.cs
namespace DataGhala2.Controllers
=======
<<<<<<< Updated upstream:DataGhala/Controllers/HomeController.cs
namespace DataGhala.Controllers
>>>>>>> dataghalaproj2:DataGhala/Controllers/HomeController.cs
{
=======
namespace DataGhala2.Controllers
{ 
>>>>>>> Stashed changes:DataGhala2/Controllers/HomeController.cs
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
<<<<<<< HEAD:DataGhala2/Controllers/HomeController.cs
        //public IActionResult Index()
        //{
        //    List<Menu> menus = _context.GetMenus("@role_id").ToList();
        //    return View(menus);
        //}
        [HttpPost]
        public IActionResult Index(int role_id)
        {
            //List<Menu> menus = _context.GetMenus(role_id).ToList();
            var menuData = _context.MenuModels.FromSqlRaw($" exec get_menu {1}").ToList();
            return View(menuData);
 
        }
=======
<<<<<<< Updated upstream:DataGhala/Controllers/HomeController.cs
=======
        [HttpPost]
        public IActionResult ShowMenu()
        {
            //public IList<Menu> GetMenu(int roleId)
            //{
            //    var menus = _context.Menus
            //        .FromSqlRaw("spGetMenu {0}", roleId)
            //        .ToList();
            //    return menus;
            //}
            //int role_id = 1;
            //SqlParameter roleId = new SqlParameter("@role_id", role_id);
            List<Menu> menutab = _context.Menus.FromSqlRaw("EXECUTE spGetMenu 1").ToList(); 
                /*new SqlParameter("role_id", 1)).ToList()*/;
            return View(menutab);
        }
        //[HttpPost]
        //public IActionResult Index(int role_id)
        //{
        //    //List<Menu> menus = _context.GetMenus(role_id).ToList();
        //    var menuData = _context.MenuModels.FromSqlRaw($" exec get_menu {1}").ToList();
        //    return View(menuData);

        //}
>>>>>>> Stashed changes:DataGhala2/Controllers/HomeController.cs
>>>>>>> dataghalaproj2:DataGhala/Controllers/HomeController.cs

        public IActionResult About()
        {
            return View();
        }
        public IActionResult Services()
        {
            return View();
        }
        public IActionResult Contact()
        {
            return View();
        }
        //public IActionResult Search()
        //{
        //    return View();
        //}


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
