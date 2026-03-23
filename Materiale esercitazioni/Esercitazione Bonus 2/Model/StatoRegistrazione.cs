namespace DotNet1.Model
{
    public class StatoRegistrazione
    {
        public Guid IDregistrazione { get; set; }
        public string Stato { get; set; }
        public string Note { get; set; }
        public DateTime DataModifica { get; set; }
        public string? AutoreModifica { get; set; }
    }
}
