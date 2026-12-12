namespace SifaPati.Models
{
    public class AsiKaydi
    {
        public int AsiKaydiId { get; set; }
        public int EvcilHayvanId { get; set; }
        public string AsiAdi { get; set; } = string.Empty;
        public DateOnly YapildigiTarih { get; set; }
        public DateOnly SonrakiDozTarihi { get; set; }
    }
}
