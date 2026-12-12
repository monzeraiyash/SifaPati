namespace SifaPati.Models
{
    public class VeterinerUzmanlikAlani
    {
        public int VeterinerId { get; set; }
        public int UzmanlikAlaniId { get; set; }
        public UzmanlikAlani UzmanlikAlani { get; set; } = null!;
    }
}
