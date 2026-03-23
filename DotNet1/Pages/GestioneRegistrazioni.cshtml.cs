using DotNet1.Data;
using DotNet1.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace DotNet1.Pages
{
    [Authorize]
    public class GestioneRegistrazioniModel : PageModel
    {
        // Contesto EF principale per registrazioni, dipartimenti e stati approvazione.
        private readonly DotNet1DBContext _context;

        // UserManager usato per identificare l'utente autenticato che modifica uno stato.
        private readonly UserManager<IdentityUser> _userManager;

        // Collezione usata dalla view per visualizzare la lista registrazioni.
        public List<EventoRegistrazione> Registrazioni { get; set; } = new List<EventoRegistrazione>();

        /// <summary>
        /// Costruttore del PageModel: riceve dipendenze dal container DI.
        /// </summary>
        public GestioneRegistrazioniModel(DotNet1DBContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        /// <summary>
        /// Gestisce la GET della pagina di gestione.
        /// Esegue una join tra registrazioni e dipartimenti per mostrare il nome del
        /// dipartimento al posto dell'ID e ordina il risultato per data registrazione.
        /// </summary>
        public void OnGet()
        {
            var query = _context.Registrazioni.Join(_context.Dipartimenti,
                reg => reg.Dipartimento,
                dip => dip.ID.ToString(),
                (reg, dip) => new EventoRegistrazione
                {
                    Id = reg.Id,
                    Nome = reg.Nome,
                    Cognome = reg.Cognome,
                    Matricola = reg.Matricola,
                    Email = reg.Email,
                    // Sostituisce il valore tecnico (Guid stringa) con il nome leggibile.
                    Dipartimento = dip.Nome,
                    DataRegistrazione = reg.DataRegistrazione
                });

            Registrazioni = query.OrderBy(d => d.DataRegistrazione).ToList();
        }

        /// <summary>
        /// Restituisce la partial view della modale di approvazione.
        /// Carica dati anagrafici registrazione e ultimo stato associato; se non esiste,
        /// prepara uno stato vuoto di default per consentire l'inserimento.
        /// </summary>
        public async Task<PartialViewResult> OnGetApprovaModalePartial(Guid idregistrazione)
        {
            ApprovazioneViewModel approvazioneviewmodel = new ApprovazioneViewModel();
            EventoRegistrazione registrazione = new EventoRegistrazione();

            try
            {
                registrazione = _context.Registrazioni.Where(r => r.Id == idregistrazione).FirstOrDefault();
                approvazioneviewmodel.Stato = _context.StatoRegistrazioni.Where(s => s.IDregistrazione == idregistrazione)
                    .OrderByDescending(d => d.DataModifica)
                    .FirstOrDefault();
            }
            catch (Exception)
            {
                // In caso di errore prepara un modello minimo e notifica in TempData.
                approvazioneviewmodel.Stato = new StatoRegistrazione();
                TempData["Messaggio"] = "Si è verificato un errore durante il caricamento dei dati. Riprova più tardi.";
            }

            approvazioneviewmodel.IDRegistrazione = idregistrazione;
            approvazioneviewmodel.Nome = registrazione.Nome;
            approvazioneviewmodel.Cognome = registrazione.Cognome;
            approvazioneviewmodel.DataRegistrazione = registrazione.DataRegistrazione;
            approvazioneviewmodel.Dipartimento = _context.Dipartimenti
                .Where(d => d.ID.ToString() == registrazione.Dipartimento)
                .Select(n => n.Nome)
                .FirstOrDefault();

            // Se non è mai stato salvato uno stato, inizializza un oggetto di default.
            if (approvazioneviewmodel.Stato == null)
            {
                approvazioneviewmodel.Stato = new StatoRegistrazione
                {
                    IDregistrazione = idregistrazione
                };
            }

            var partialViewResult = new PartialViewResult
            {
                ViewName = "_ApprovazioneModalePartial",
                ViewData = new ViewDataDictionary<ApprovazioneViewModel>(ViewData, approvazioneviewmodel)
            };

            // Mantiene firma async ritornando il risultato come Task completato.
            return await Task.FromResult(partialViewResult);
        }

        /// <summary>
        /// Gestisce il submit della modale di approvazione.
        /// Valida il modello, evita duplicati identici dell'ultimo stato e registra una nuova
        /// riga di storico con timestamp e autore della modifica.
        /// </summary>
        public async Task<IActionResult> OnPostApprovaAsync(ApprovazioneViewModel model)
        {
            var utentecollegato = await _userManager.GetUserAsync(User).ConfigureAwait(false);

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Si è verificato un errore durante l'approvazioneviewmodel della registrazione. Controlla i dati inseriti e riprova.";
                return RedirectToPage();
            }

            var registrazioneesistente = _context.StatoRegistrazioni
                .Where(s => s.IDregistrazione == model.IDRegistrazione)
                .FirstOrDefault();

            // Non inserisce una nuova riga se stato e note sono identici all'esistente.
            if (registrazioneesistente != null)
            {
                if (registrazioneesistente.IDregistrazione == model.IDRegistrazione
                    && registrazioneesistente.Stato == model.Stato.Stato
                    && registrazioneesistente.Note == model.Stato.Note)
                {
                    TempData["ErrorMessage"] = "Nessuna operazione effettuata, stato registrazione già esistente.";
                    return RedirectToPage();
                }
            }

            var nuovaregistrazione = new StatoRegistrazione
            {
                IDregistrazione = model.IDRegistrazione,
                Stato = model.Stato.Stato,
                Note = model.Stato.Note,
                DataModifica = DateTime.Now,
                AutoreModifica = utentecollegato.UserName
            };

            _context.StatoRegistrazioni.Add(nuovaregistrazione);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Stato della registrazione aggiornato con successo.";
            return RedirectToPage();
        }
    }
}
