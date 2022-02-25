using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DataGhala2.Models
{
    public class Subject
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string UniqueId { get; set; }
        [Required]
        public string SubjectName { get; set; }
        [Required]
        public string NatureOfTransaction { get; set; }
        [Required]
        public string Author { get; set; }
        [Required]
        public string Publisher { get; set; }
        [Required]
        public string PublicationDetails { get; set; }
        [Required]
        public string Source { get; set; }
    }
}
