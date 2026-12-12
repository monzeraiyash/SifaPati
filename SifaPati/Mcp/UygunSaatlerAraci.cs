using System.ComponentModel;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using SifaPati.Models.Dto;
using SifaPati.Services;

namespace SifaPati.Mcp;

[McpServerToolType]
public class UygunSaatlerAraci(RandevuService randevular)
{
    [McpServerTool(Name = "uygun_saatler", ReadOnly = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("Seçilen hizmet ve tarihte müsait hekimleri ve olası randevu başlangıçlarını getirir. " +
        "Her aralığın ilk ve son dakikası dahildir. Saatler İstanbul saatidir.")]
    public async Task<UygunSaatlerDto> GetirAsync(
        [Description("Hizmetler sayfasında görünen hizmet numarası.")] int hizmetId,
        [Description("Randevu tarihi (YYYY-MM-DD).")] DateOnly tarih,
        CancellationToken iptal)
    {
        if (hizmetId <= 0) throw new McpException("Geçerli bir hizmet numarası girin.");
        if (tarih < RandevuService.Bugun) throw new McpException("Bugünü veya sonraki bir tarihi seçin.");

        return await randevular.HizmetSaatleriniGetirAsync(hizmetId, tarih, iptal)
            ?? throw new McpException("Seçilen hizmet bulunamadı.");
    }
}
