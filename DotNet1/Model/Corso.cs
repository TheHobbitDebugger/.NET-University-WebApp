using System.ComponentModel.DataAnnotations;

namespace DotNet1.Model
{
    public class Corso
    {
        [Key]
        public Guid ID { get; set; }
        public string Nome { get; set; }
        public string Codice { get; set; }
        public string Descrizione { get; set; }
    }
}
