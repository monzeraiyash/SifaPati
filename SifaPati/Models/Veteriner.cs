namespace SifaPati.Models
{
    public class Veteriner
    {
        public int VeterinerId { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string KullaniciId { get; set; } = string.Empty;
        public List<VeterinerUzmanlikAlani> VeterinerUzmanliklari { get; set; } = [];
        public List<VeterinerHizmet> VeterinerHizmetleri { get; set; } = [];
        public List<VeterinerMusaitligi> Musaitlikler { get; set; } = [];
    }
}
