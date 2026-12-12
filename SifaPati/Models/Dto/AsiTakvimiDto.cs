namespace SifaPati.Models.Dto;

public record AsiKaydiDto(int AsiKaydiId, string AsiAdi, DateOnly YapildigiTarih, DateOnly SonrakiDozTarihi);

public record YaklasanDozDto(string AsiAdi, DateOnly SonrakiDozTarihi);

public record AsiTakvimiDto(int HayvanId, string HayvanAdi,
    IReadOnlyList<AsiKaydiDto> AsiGecmisi, IReadOnlyList<YaklasanDozDto> YaklasanDozlar);
