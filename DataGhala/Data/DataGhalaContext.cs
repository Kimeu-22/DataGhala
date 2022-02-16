using DataGhala.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DataGhala.Data
{
    public class DataGhalaContext : DbContext
    {
        public DataGhalaContext(DbContextOptions<DataGhalaContext> opt) : base(opt)
        {

        }
        public DbSet<Subject> Subjects;
        public DbSet<DataGhala.Models.Subject> Subject { get; set; }
    }
}
