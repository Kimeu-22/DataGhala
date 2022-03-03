using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DataGhala2.Models
{
    public class MenuTab
    {
        [Key]
        public int MenuOrder { get; set; }
        public string MenuName { get; set; }
        public string MenuIcon { get; set; }
        public string PageUrl { get; set; }
        //public string MenuSelected;
        public List<MenuTab> MenuList;

        public class SubMenuTab
        {
            public int SubMenuOrder;
            public string SubMenuName;
            public string PageUrl;
            public bool CanAccess;
        }


    }
}
