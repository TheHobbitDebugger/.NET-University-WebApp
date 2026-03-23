using System.ComponentModel.DataAnnotations;

namespace DotNet1.Model
{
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
        [Matricola]
        public string Matricola { get; set; }

        [Required(ErrorMessage = "Inserisci l'indirizzo email.")]
        [EmailAddress(ErrorMessage = "Inserire un indirizzo Email valido")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Seleziona un dipartimento valido.")]
        public string Dipartimento { get; set; }
        public DateTime DataRegistrazione { get; set; } = DateTime.Now;
    }

}
