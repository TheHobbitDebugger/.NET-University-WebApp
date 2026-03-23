using DotNet1.Data;
using DotNet1.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DotNet1.Pages
{
    public class RegistrazioneModel : PageModel
    {
        // Contesto EF usato per leggere/scrivere registrazioni e dipartimenti.
        private readonly DotNet1DBContext _context;

        // Modello legato al form della pagina; viene popolato automaticamente dalla POST.
        [BindProperty]
        public EventoRegistrazione Registrazione { get; set; }

        // Messaggio di feedback mostrato in pagina (successo/errore).
        public string Messaggio { get; set; }

        // Flag usato dalla view per distinguere feedback errore da feedback positivo.
        public bool Errore { get; set; } = false;

        // Elenco dipartimenti mostrato nella select del form.
        public List<SelectListItem> Dipartimenti { get; set; } = new List<SelectListItem>();

        /// <summary>
        /// Costruttore del PageModel: riceve il contesto database dalla dependency injection.
        /// </summary>
        public RegistrazioneModel(DotNet1DBContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Gestisce la richiesta GET iniziale della pagina registrazione.
        /// Recupera eventuale messaggio salvato in TempData (dopo redirect) e
        /// prepara i dati necessari alla UI, in particolare la lista dipartimenti.
        /// </summary>
        public void OnGet()
        {
            if (TempData["Messaggio"] != null)
            {
                Messaggio = TempData["Messaggio"] as string;
            }

            // Caricamento dati necessari al rendering del form.
            CaricaDati();
        }

        /// <summary>
        /// Gestisce la POST del modulo di registrazione.
        /// Esegue validazione input, verifica duplicati per email, salva il record
        /// e usa il pattern Post/Redirect/Get per evitare reinvii accidentali del form.
        /// </summary>
        public IActionResult OnPost()
        {
            // Blocca il salvataggio se il modello non supera le regole DataAnnotations.
            if (!ModelState.IsValid)
            {
                Errore = true;
                Messaggio = "ERRORE - Dati non validi";
                CaricaDati();
                return Page();
            }

            // Impedisce registrazioni duplicate della stessa email.
            var listaesistenti = _context.Registrazioni.Where(r => r.Email == Registrazione.Email).Any();
            if (listaesistenti)
            {
                Errore = true;
                Messaggio = "Errore, utente già registrato";
                CaricaDati();
                return Page();
            }

            // Genera chiave primaria lato applicazione prima del salvataggio.
            Registrazione.Id = Guid.NewGuid();

            try
            {
                // Persistenza della nuova registrazione nel database.
                _context.Registrazioni.Add(Registrazione);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                // Gestione errore tecnico: preserva la pagina e mostra dettaglio utile al debug.
                Errore = true;
                Messaggio = "ERRORE - Si è verificato un errore durante la registrazione. Dettagli: " + ex.Message;
                CaricaDati();
                return Page();
            }

            // Messaggio finale personalizzato visualizzato dopo redirect.
            Messaggio = "Gentile " + Registrazione.Nome + " " + Registrazione.Cognome + " la registrazione è avvenuta con successo. " +
                "Controlla la tua casella di posta all'indirizzo " + Registrazione.Email + " per le future comunicazioni.";

            // Resetta stato del form per una nuova eventuale compilazione.
            Registrazione = new EventoRegistrazione();
            ModelState.Clear();
            CaricaDati();

            // Post/Redirect/Get: salva il messaggio in TempData e redirige alla GET.
            TempData["Messaggio"] = Messaggio;
            return RedirectToPage();
        }

        /// <summary>
        /// Carica dati di supporto alla view.
        /// Traduce i dipartimenti dal database in elementi selezionabili per la dropdown,
        /// aggiungendo una voce iniziale neutra per guidare la scelta dell'utente.
        /// </summary>
        private void CaricaDati()
        {
            var listadipartimenti = _context.Dipartimenti.ToList();
            Dipartimenti.Add(new SelectListItem { Text = "Seleziona il dipartimento", Value = "" });

            foreach (Dipartimento dipartimento in listadipartimenti)
            {
                Dipartimenti.Add(new SelectListItem
                {
                    Text = dipartimento.Nome,
                    Value = dipartimento.ID.ToString()
                });
            }
        }
    }
}
