using System.Globalization;
using System.Text.Json;
using ModelContextProtocol;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace SifaPati.Mcp;

public static class McpHatalari
{
    public static McpRequestHandler<CallToolRequestParams, CallToolResult> Yakala(
        McpRequestHandler<CallToolRequestParams, CallToolResult> sonraki) => async (istek, iptal) =>
    {
        try
        {
            return await sonraki(istek, iptal);
        }
        catch (McpException hata) when (hata is not McpProtocolException)
        {
            return Hata(hata.Message);
        }
        catch (ArgumentException hata) when (hata.ParamName == "arguments")
        {
            return Hata("Aracın zorunlu alanlarını doldurun.");
        }
        catch (JsonException)
        {
            // SDK, biçimi hatalı parametreleri araç metodu çalışmadan önce reddeder.
            var alanlar = istek.Params?.Arguments;
            if (alanlar != null)
            {
                if (alanlar.TryGetValue("tarih", out var tarih) && (tarih.ValueKind != JsonValueKind.String ||
                    !DateOnly.TryParseExact(tarih.GetString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _)))
                    return Hata("YYYY-MM-DD biçiminde geçerli bir tarih girin.");
                if (alanlar.TryGetValue("saat", out var saat) && saat.ValueKind != JsonValueKind.String)
                    return Hata("Başlangıç saatini HH:mm biçiminde girin.");
                if (alanlar.TryGetValue("hayvanAdi", out var ad) && ad.ValueKind != JsonValueKind.String)
                    return Hata("Hayvan adını metin olarak girin.");
            }
            return Hata("Numaraları pozitif tam sayı olarak girin.");
        }
    };

    private static CallToolResult Hata(string mesaj) => new()
    {
        IsError = true,
        Content = [new TextContentBlock { Text = mesaj }]
    };
}
