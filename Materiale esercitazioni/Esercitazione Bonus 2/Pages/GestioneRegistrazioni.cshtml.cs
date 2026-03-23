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
        // Inietto il contesto del database
        private DotNet1DBContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public List<Model.EventoRegistrazione> Registrazioni { get; set; } = new List<Model.EventoRegistrazione>();
        // Costruttore che accetta il contesto del database
        public GestioneRegistrazioniModel(DotNet1DBContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public void OnGet()
        {
            //Effettuo il caricamento dei dati della pagina
            var query = _context.Registrazioni.Join(_context.Dipartimenti,
                reg => reg.Dipartimento,
                dip => dip.ID.ToString(),
                (reg, dip) => new Model.EventoRegistrazione
                {
                    Id = reg.Id,
                    Nome = reg.Nome,
                    Cognome = reg.Cognome,
                    Matricola = reg.Matricola,
                    Email = reg.Email,
                    Dipartimento = dip.Nome, // Sostituisco il codice con il nome del dipartimento
                    DataRegistrazione = reg.DataRegistrazione
                });

            this.Registrazioni = query.OrderBy(d => d.DataRegistrazione).ToList();
        }

        public async Task<PartialViewResult> OnGetApprovaModalePartial(Guid idregistrazione)
        { 
            
            ApprovazioneViewModel approvazioneviewmodel = new ApprovazioneViewModel();
            var registrazione = new EventoRegistrazione();
            try
            {
                registrazione = _context.Registrazioni.Where(r => r.Id == idregistrazione).FirstOrDefault();
                approvazioneviewmodel.Stato = _context.StatoRegistrazioni.Where(s => s.IDregistrazione == idregistrazione)
                    .OrderByDescending(d => d.DataModifica)
                    .FirstOrDefault();
            }
            catch (Exception ex) 
            {
                
                approvazioneviewmodel.Stato = new StatoRegistrazione();
                TempData["Messaggio"] = "Si è verificato un errore durante il caricamento dei dati. Riprova più tardi.";
            }

            approvazioneviewmodel.IDRegistrazione = idregistrazione;
            approvazioneviewmodel.Nome = registrazione.Nome;
            approvazioneviewmodel.Cognome = registrazione.Cognome;
            approvazioneviewmodel.DataRegistrazione = registrazione.DataRegistrazione;
            approvazioneviewmodel.Dipartimento = _context.Dipartimenti.Where(d => d.ID.ToString() == registrazione.Dipartimento).Select(n => n.Nome).FirstOrDefault();

            //Controllo se esiste uno stato per la registrazione, altrimenti ne creo uno di default
            if (approvazioneviewmodel.Stato == null)
            {
                // Nessuna riga trovata: creo un nuovo oggetto StatoRegistrazione di default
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

            return await Task.FromResult(partialViewResult);
        }

        public async Task<IActionResult> OnPostApprovaAsync(ApprovazioneViewModel model)
        {
            var utentecollegato = await _userManager.GetUserAsync(User).ConfigureAwait(false);

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Si è verificato un errore durante l'approvazioneviewmodel della registrazione. Controlla i dati inseriti e riprova.";
                return RedirectToPage();
            }
            var registrazioneesistente = _context.StatoRegistrazioni.Where(s => s.IDregistrazione == model.IDRegistrazione).FirstOrDefault();
            if (registrazioneesistente != null)
            {
                if(registrazioneesistente.IDregistrazione == model.IDRegistrazione 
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
