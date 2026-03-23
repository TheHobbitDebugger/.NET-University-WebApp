using DotNet1.Model;
using Microsoft.EntityFrameworkCore;

namespace DotNet1.Data
{
    // Context Entity Framework principale dell'applicazione.
    // Centralizza accesso a tabelle di dominio (registrazioni, dipartimenti, stati).
    public class DotNet1DBContext : DbContext
    {
        public DbSet<Dipartimento> Dipartimenti { get; set; }
        public DbSet<EventoRegistrazione> Registrazioni { get; set; }
        public DbSet<StatoRegistrazione> StatoRegistrazioni { get; set; }

        /// <summary>
        /// Inizializza il contesto con le opzioni fornite dal container DI.
        /// Le opzioni includono provider SQL Server, connection string e configurazioni EF.
        /// </summary>
        public DotNet1DBContext(DbContextOptions<DotNet1DBContext> options) : base(options)
        {
        }

        /// <summary>
        /// Definisce la modellazione avanzata del database oltre alle convenzioni automatiche.
        /// In particolare imposta una chiave composta su StatoRegistrazione per storicizzare
        /// i cambi di stato della stessa registrazione in momenti diversi.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelbuilder)
        {
            modelbuilder.Entity<StatoRegistrazione>()
                .HasKey(c => new { c.Stato, c.DataModifica });
        }
    }
}
