using Microsoft.EntityFrameworkCore;
using PartiesData.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PartiesData
{
    public class PartiesProjectContext:DbContext
    {
        public PartiesProjectContext(DbContextOptions<PartiesProjectContext> options) : base(options) { }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<Party> Parties { get; set; }
    }
}
