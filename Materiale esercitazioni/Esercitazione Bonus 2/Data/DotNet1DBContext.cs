using DotNet1.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Reflection.Emit;

namespace DotNet1.Data
{
    //Definisce una classe che eredita dalla DbContext
    public class DotNet1DBContext :DbContext
    {
        public DbSet<Dipartimento> Dipartimenti { get; set; }
        public DbSet<EventoRegistrazione> Registrazioni { get; set; }
        public DbSet<StatoRegistrazione> StatoRegistrazioni { get; set; }

        public DotNet1DBContext(DbContextOptions<DotNet1DBContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelbuilder) 
        {
            modelbuilder.Entity<StatoRegistrazione>()
                .HasKey(c => new { c.Stato, c.DataModifica });

        }
    }

}
