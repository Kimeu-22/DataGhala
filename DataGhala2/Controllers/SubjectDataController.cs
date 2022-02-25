using DataGhala2.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace DataGhala2.Controllers
{
    public class SubjectDataController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SubjectDataController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet] //Action to post data to a field for display for the user 
        public async Task<IActionResult> Display (string IndSearch)
        {
            ViewData["GetSubjectDetails"] = IndSearch;
            ViewBag.Showlist = false;
            var indquery = from x in _context.Subject select x;

            if (!string.IsNullOrEmpty(IndSearch))
            {
                ViewBag.Showlist = true;
                indquery = indquery.Where(x => x.UniqueId.Contains(IndSearch) || x.SubjectName.Contains(IndSearch));

            }
            return View(await indquery.AsNoTracking().ToListAsync());
            //return View(await _context.Individuals.ToListAsync());
        }

    }
}
