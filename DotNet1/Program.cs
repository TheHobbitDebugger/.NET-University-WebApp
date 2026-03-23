using DotNet1.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

// Crea il builder dell'applicazione, carica configurazione e dependency injection.
var builder = WebApplication.CreateBuilder(args);

// Registra il supporto alle Razor Pages, base UI dell'applicazione.
builder.Services.AddRazorPages();

// Recupera la stringa di connessione dal file appsettings.
var connstrLocal = builder.Configuration.GetConnectionString("DotNet1DBContext");

// Registra il DbContext applicativo usato per registrazioni, dipartimenti e stati.
builder.Services.AddDbContext<DotNet1DBContext>(options =>
    options.UseSqlServer(connstrLocal));

// Registra il DbContext dedicato a Identity (utenti, ruoli, credenziali).
builder.Services.AddDbContext<DotNet1IdentityContext>(options =>
    options.UseSqlServer(connstrLocal));

// Configura il servizio Identity con policy password e regole account.
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    // Regole di complessità password: riducono account deboli in fase di registrazione.
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;

    // Regole account: email univoca obbligatoria, conferma account non richiesta.
    options.SignIn.RequireConfirmedAccount = false;
    options.User.RequireUniqueEmail = true;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<DotNet1IdentityContext>();

// Crea l'istanza finale dell'applicazione e congela la configurazione dei servizi.
var app = builder.Build();

// Abilita file statici (CSS, JS, immagini) dalla cartella wwwroot.
app.UseStaticFiles();

// Attiva middleware di autenticazione e autorizzazione per Identity.
app.UseAuthentication();
app.UseAuthorization();

// Mappa le Razor Pages su endpoint HTTP.
app.MapRazorPages();

// Avvia il web server e mette l'app in ascolto delle richieste.
app.Run();
