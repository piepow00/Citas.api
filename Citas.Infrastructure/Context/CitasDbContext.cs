using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Citas.Domain.Entities;

namespace Citas.Infrastructure.Context
{
    public class CitasDbContext : DbContext
    {
        public CitasDbContext() : base("CitasDb")
        {
        }

        public DbSet<Cita> Citas { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cita>();

            base.OnModelCreating(modelBuilder);
        }
    }
}
