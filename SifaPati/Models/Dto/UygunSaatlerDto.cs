namespace SifaPati.Models.Dto;

public record UygunSaatlerDto(int HizmetId, string HizmetAdi, int SureDakika, DateOnly Tarih,
    IReadOnlyList<HekimSaatAraligiDto> Saatler);

public record HekimSaatAraligiDto(int VeterinerId, string HekimAdi, string IlkBaslangic, string SonBaslangic);
