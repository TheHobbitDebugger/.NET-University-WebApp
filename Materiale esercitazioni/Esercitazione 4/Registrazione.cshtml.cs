
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;

namespace DotNet1.Pages
{
    public class RegistrazioneModel : PageModel
    {
        [BindProperty]
        public EventoRegistrazione Registrazione { get; set; }
        
        public string Messaggio { get; set; }

        public bool Errore { get; set; } = false;

        public List<SelectListItem> Dipartimenti { get; } = new List<string>
{   "Seleziona",
    "Dipartimento 1", "Dipartimento 2", "Dipartimento 3", "Dipartimento 4",
    "Dipartimento 5", "Dipartimento 6", "Dipartimento 7", "Dipartimento 8",
    "Dipartimento 9", "Dipartimento 10", "Dipartimento 11", "Dipartimento 12", "Dipartimento 13"
}
.Select(d => new SelectListItem { Text = d, Value = d })
.ToList();

        public void OnGet()
        {
           if (TempData["Messaggio"] != null)
             {
                 Messaggio = TempData["Messaggio"] as string;

             }
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                Errore = true;
                Messaggio = "ERRORE - Dati non validi";
                return Page();
            }

            Messaggio = "Gentile " + Registrazione.Nome + " " + Registrazione.Cognome + " la registrazione è avvenuta con successo. "+ 
                "Controlla la tua casella di posta all'indirizzo " + Registrazione.Email + " per le future comunicazioni.";
            Registrazione = new EventoRegistrazione();
            ModelState.Clear();
			
			//Utilizzo di [TempData] e RedirectToPage per evitare il postback
            TempData["Messaggio"] = Messaggio;
            return RedirectToPage();
        }

    }

    public class EventoRegistrazione
    {
    public Guid Id { get; set; }
    [Required(ErrorMessage = "Inserici il nome.")]
    [StringLength(200)]

    [RegularExpression("^[a-zA-Z ]+$", ErrorMessage = "Il campo Nome deve contenere solo lettere.")]

    public string Nome { get; set; }
    [Required(ErrorMessage = "Inserici il cognome.")]
    [StringLength(200)]

    [RegularExpression("^[a-zA-Z ]+$", ErrorMessage = "Il campo Cognome deve contenere solo lettere.")]

    public string Cognome { get; set; }
    [StringLength(6)]
    public string Matricola { get; set; }

    [Required(ErrorMessage = "Inserisci l'indirizzo email.")]
    [EmailAddress(ErrorMessage = "Inserire un indirizzo Email valido")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Seleziona un dipartimento valido.")]
    public string Dipartimento { get; set; }
    
	public DateTime DataRegistrazione { get; set; } = DateTime.Now;

    }
}