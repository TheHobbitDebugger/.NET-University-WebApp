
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

        }

        public IActionResult OnPost()
        {
            

            Messaggio = "Gentile " + Registrazione.Nome + " " + Registrazione.Cognome + " la registrazione è avvenuta con successo. "+ 
                "Controlla la tua casella di posta all'indirizzo " + Registrazione.Email + " per le future comunicazioni.";
            Registrazione = new EventoRegistrazione();
            ModelState.Clear();
            return Page();
        }

    }

    public class EventoRegistrazione
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Cognome { get; set; }
        public string Matricola { get; set; }
        public string Email { get; set; }
        public string Dipartimento { get; set; }
        public string CorsoDiStudio { get; set; }
        public DateTime DataRegistrazione { get; set; } = DateTime.Now;
    }
}