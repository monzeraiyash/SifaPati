namespace SifaPati.Models
{
    public class VeterinerMusaitligi
    {
        public int VeterinerMusaitligiId { get; set; }
        public int VeterinerId { get; set; }
        public DayOfWeek Gun { get; set; }
        public TimeOnly Baslangic { get; set; }
        public TimeOnly Bitis { get; set; }
    }
}
