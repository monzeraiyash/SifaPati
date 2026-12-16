using System.ComponentModel;
using System.Security.Claims;
using ModelContextProtocol;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using SifaPati.Models.Dto;
using SifaPati.Services;

namespace SifaPati.Mcp;

[McpServerToolType]
public class AsiTakvimiAraci(EvcilHayvanService hayvanlar, AsiKaydiService asilar)
{
    [McpServerTool(Name = "asi_takvimi", ReadOnly = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("Üyenin kendi hayvanının aşı geçmişini ve bugünden itibaren planlanan dozlarını getirir.")]
    public async Task<AsiTakvimiDto> TakvimiGetirAsync(
        RequestContext<CallToolRequestParams> istek,
        [Description("Evcil hayvanın adı.")] string hayvanAdi,
        CancellationToken iptal,
        [Description("Üyenin aynı adlı birden fazla hayvanı varsa seçilen hayvanın numarası.")] int? hayvanId = null)
    {
        var sahipId = istek.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (sahipId == null) throw new McpException("Üye kimliği doğrulanamadı.");
        if (string.IsNullOrWhiteSpace(hayvanAdi)) throw new McpException("Hayvan adını girin.");
        if (hayvanId is <= 0) throw new McpException("Geçerli bir hayvan numarası girin.");

        var numaralar = await hayvanlar.AdaGoreNumaralariGetirAsync(sahipId, hayvanAdi.Trim(), hayvanId, iptal);
        const string bulunamadi = "Hesabınızda bu bilgilerle eşleşen hayvan bulunamadı.";
        if (numaralar.Count == 0) throw new McpException(bulunamadi);
        if (numaralar.Count > 1)
            throw new McpException($"Bu adda birden fazla hayvanınız var. Hayvan numarasını (hayvanId) da girin. Numaralar: {string.Join(", ", numaralar)}.");

        return await asilar.TakvimiGetirAsync(sahipId, numaralar[0], iptal) ?? throw new McpException(bulunamadi);
    }
}
