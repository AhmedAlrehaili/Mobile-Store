using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FinalProject.Models;

namespace FinalProject.Data
{
    public class FinalProjectContext : DbContext
    {
        public FinalProjectContext (DbContextOptions<FinalProjectContext> options)
            : base(options)
        {
        }


        public DbSet<FinalProject.Models.items> items { get; set; } = default!;
        public DbSet<FinalProject.Models.useraccounts> useraccounts { get; set; } = default!;
        public DbSet<FinalProject.Models.orders> orders { get; set; } = default!;
        public DbSet<FinalProject.Models.phoneorderline> phoneorderline { get; set; } = default!;


        public DbSet<report> report { get; set; } = default!;



    }
}
