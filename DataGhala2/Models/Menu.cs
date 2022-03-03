<<<<<<< HEAD
﻿using System.ComponentModel.DataAnnotations;
=======
﻿using DataGhala2.Data;
using System.ComponentModel.DataAnnotations;
>>>>>>> dataghalaproj2

namespace DataGhala2.Models
{
    public class Menu
    {
<<<<<<< HEAD
=======
        private readonly ApplicationDbContext _context;

        public Menu(ApplicationDbContext context)
        {
            _context = context;  
        }
>>>>>>> dataghalaproj2
        
        public int Id { get; set; }
        [StringLength(100)]
        public string PageUrl { get; set; }
        [StringLength(30)]
        public string MenuIcon { get; set; }
        [StringLength(50)]
        public string MainMenuName { get; set; }
        [StringLength(50)]
        public string SubMenuName { get; set; }
        public int? SubMenuOrder { get; set; }
        [StringLength(20)]
        public string MenuType {get; set; }
        public int MenuOrder { get; set; }

<<<<<<< HEAD
=======
        

>>>>>>> dataghalaproj2
    }
}
