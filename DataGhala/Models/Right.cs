using System;
using System.ComponentModel.DataAnnotations;

namespace DataGhala2.Models
{
    public class Right
    {
        public int Id { get; set; }
        [StringLength(50)]
        public string RoleName { get; set; }
        [StringLength(20)]
        public string RoleType { get; set; }
        [StringLength(250)]
        public string Remarks { get; set; }
        public bool IsSysAdmin { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime CreatedOn { get; set; }
    }
}
