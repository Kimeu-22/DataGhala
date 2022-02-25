using DataGhala2.Data;
using DataGhala2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace DataGhala2.Controllers
{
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
