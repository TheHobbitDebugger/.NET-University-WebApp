
using DotNet1.Data;
using DotNet1.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;
using DotNet1.Model;

namespace DotNet1.Pages
{
    public class RegistrazioneModel : PageModel
    {
        private DotNet1DBContext _context;

        [BindProperty]
        public EventoRegistrazione Registrazione { get; set; }
        
        public string Messaggio { get; set; }

        public bool Errore { get; set; } = false;

        public List<SelectListItem> Dipartimenti { get; set; } = new List<SelectListItem>();

        public RegistrazioneModel(DotNet1DBContext context) 
        {
            _context = context;
        }

        public void OnGet()
        {
			if (TempData["Messaggio"] != null)
			{
				Messaggio = TempData["Messaggio"] as string;
			}

            //Effettuo il caricamento dei dati della pagina
            this.CaricaDati();
        }

        public IActionResult OnPost()
        {
            //Controllo se il modello dati è valido
            if (!ModelState.IsValid)
            {
                Errore = true;
                Messaggio = "ERRORE - Dati non validi";
                return Page();
            }

            Registrazione.Id = Guid.NewGuid();

            try
            {                 //Aggiungo la registrazione al database
                _context.Registrazioni.Add(Registrazione);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                Errore = true;
                Messaggio = "ERRORE - Si è verificato un errore durante la registrazione. Dettagli: " + ex.Message;
                this.CaricaDati();
                return Page();
            }


            Messaggio = "Gentile " + Registrazione.Nome + " " + Registrazione.Cognome + " la registrazione è avvenuta con successo. "+ 
                "Controlla la tua casella di posta all'indirizzo " + Registrazione.Email + " per le future comunicazioni.";
            
            //Pulisco il modello
            Registrazione = new EventoRegistrazione();
            ModelState.Clear();
            //Effettuo il caricamento dei dati della pagina
            this.CaricaDati();
			
			//Utilizzo di [TempData] e RedirectToPage per evitare il postback
			TempData["Messaggio"] = Messaggio;
			return RedirectToPage();
        }
        private void CaricaDati()
        {
            //Carica i dati del modello necessari alla visualizzazione
            var listadipartimenti = _context.Dipartimenti.ToList();
            Dipartimenti.Add(new SelectListItem { Text = "Seleziona il dipartimento", Value = "" });
            foreach (Dipartimento dipartimento in listadipartimenti)
            {
                Dipartimenti.Add(new SelectListItem { Text = dipartimento.Nome, Value = dipartimento.ID.ToString() });
            }
        }
    }

    
    


    

}