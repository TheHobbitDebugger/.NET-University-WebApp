using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DotNet1.Data;

// Context Identity scaffolded: gestisce persistenza dati utente/ruolo dell'area Identity.
public class DotNet1Context : IdentityDbContext<IdentityUser>
{
    /// <summary>
    /// Costruttore del contesto scaffolded Identity.
    /// Riceve opzioni EF (provider e connessione) da dependency injection.
    /// </summary>
    public DotNet1Context(DbContextOptions<DotNet1Context> options)
        : base(options)
    {
    }

    /// <summary>
    /// Hook per personalizzare il modello di Identity generato automaticamente.
    /// Viene mantenuto il comportamento standard invocando la configurazione base.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Aggiungere qui eventuali override di nomi tabella, indici o relazioni.
    }
}
