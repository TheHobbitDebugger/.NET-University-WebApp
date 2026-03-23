namespace DotNet1.Model
{
    public class ApprovazioneViewModel
    {
        public Guid IDRegistrazione { get; set; }
        public string? Nome { get; set; }
        public string? Cognome { get; set; }
        public DateTime DataRegistrazione { get; set; }
        public string? Dipartimento { get; set; }
        public StatoRegistrazione Stato {  get; set; }
    }
}
