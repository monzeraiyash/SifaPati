namespace SifaPati.Models
{
    public class EvcilHayvan
    {
        public int EvcilHayvanId { get; set; }
        public string SahipId { get; set; } = string.Empty;
        public string Ad { get; set; } = string.Empty;
        public string Tur { get; set; } = string.Empty;
        public string Irk { get; set; } = string.Empty;
        public DateOnly DogumTarihi { get; set; }
        public decimal Kilo { get; set; }
        public List<AsiKaydi> AsiKayitlari { get; set; } = [];
    }
}
