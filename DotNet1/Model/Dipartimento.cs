using System.ComponentModel.DataAnnotations;

namespace DotNet1.Model
{
    public class Dipartimento
    {
        [Key]
        public Guid ID { get; set; }
        public string Nome { get; set; }
        public string NomeBreve { get; set; }


    }


}
