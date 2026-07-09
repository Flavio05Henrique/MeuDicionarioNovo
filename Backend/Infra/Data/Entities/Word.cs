namespace MeuDicionarioNovo.Infra.Data.Entities
{
    public class Word
    {
        public long Id { get; set; }
        public string Base { get; set; }
        public string[] Tags { get; set; } 
        public string Definition { get; set; }
        public DateTimeOffset Date { get; set; }
    }
}
