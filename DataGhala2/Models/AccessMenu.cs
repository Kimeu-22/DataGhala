using System.ComponentModel.DataAnnotations;

namespace DataGhala2.Models
{
    public class AccessMenu
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        [StringLength(50)]
        public string MainMenuName { get; set; }
        [StringLength(50)]
        public string SubMenuName { get; set; }
        [StringLength(100)]
        public string PageUrl { get; set; }
        public bool CanAccess { get; set; }
        public int MenuOrder { get; set; }
        public int? SubMenuOrder { get; set; }

    }
}
