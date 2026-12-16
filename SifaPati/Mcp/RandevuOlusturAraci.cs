using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using ModelContextProtocol;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using SifaPati.Services;

namespace SifaPati.Mcp;

[McpServerToolType]
public class RandevuOlusturAraci(RandevuService randevular, HizmetService hizmetler)
{
    [McpServerTool(Name = "randevu_olustur", ReadOnly = false, Destructive = false, OpenWorld = false)]
    [Description("Üyenin kendi hayvanı için seçtiği randevuyu Bekliyor durumunda kaydeder. Saat uygun değilse sebebini bildirir.")]
    public async Task<string> OlusturAsync(RequestContext<CallToolRequestParams> istek,
        [Description("Hayvanlarım sayfasında görünen hayvan numarası.")] int hayvanId,
        [Description("Seçilen hizmetin numarası.")] int hizmetId,
        [Description("uygun_saatler sonucundaki veteriner numarası.")] int veterinerId,
        [Description("Randevu tarihi (YYYY-MM-DD).")] DateOnly tarih,
        [Description("İstanbul saatine göre başlangıç saati (HH:mm).")] string saat,
        CancellationToken iptal)
    {
        var sahipId = istek.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (sahipId == null) throw new McpException("Üye kimliği doğrulanamadı.");
        if (hayvanId <= 0) throw new McpException("Geçerli bir hayvan numarası girin.");
        if (hizmetId <= 0) throw new McpException("Geçerli bir hizmet numarası girin.");
        if (veterinerId <= 0) throw new McpException("Geçerli bir veteriner numarası girin.");
        if (!TimeOnly.TryParseExact(saat, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var baslangic))
            throw new McpException("Başlangıç saatini HH:mm biçiminde girin.");

        var hizmet = await hizmetler.GetirAsync(hizmetId, iptal);
        if (hizmet == null) throw new McpException("Seçilen hizmet bulunamadı.");

        var hata = await randevular.KaydetAsync(sahipId, hayvanId, hizmetId, veterinerId, tarih, baslangic,
            hizmet.SureDakika, hizmet.Ucret, iptal);
        if (hata != null) throw new McpException(hata);
        return "Randevu talebiniz kaydedildi. Durum: Bekliyor.";
    }
}
