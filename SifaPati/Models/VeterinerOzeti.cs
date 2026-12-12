namespace SifaPati.Models
{
    public record VeterinerOzeti(int VeterinerId, string AdSoyad,
        List<UzmanlikAlani> UzmanlikAlanlari, List<Hizmet> Hizmetler);
}
