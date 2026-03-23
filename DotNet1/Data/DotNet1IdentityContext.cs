using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DotNet1.Data;

// Context EF dedicato alle tabelle di ASP.NET Identity (utenti, ruoli, claim, token).
public class DotNet1IdentityContext : IdentityDbContext<IdentityUser>
{
    /// <summary>
    /// Inizializza il contesto Identity usando le opzioni configurate in Program.cs.
    /// </summary>
    public DotNet1IdentityContext(DbContextOptions<DotNet1IdentityContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Punto di estensione per personalizzare il modello Identity.
    /// Attualmente mantiene la configurazione standard chiamando la base.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Inserire qui eventuali personalizzazioni di mapping/tabelle Identity.
    }
}
