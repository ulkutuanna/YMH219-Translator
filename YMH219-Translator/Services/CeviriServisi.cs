using System.Net.Http;
using System.Text.Json;

namespace YMH219_Translator.Services;

public class CeviriHatasi : Exception
{
    public CeviriHatasi(string mesaj, Exception? ic = null) : base(mesaj, ic) { }
}

public class CeviriServisi
{
    private static readonly HttpClient _http = new()
    {
        Timeout = TimeSpan.FromSeconds(10)
    };

    private const string TabanAdres = "https://api.mymemory.translated.net/get";

    public async Task<string> CevirAsync(string metin, string kaynakDil, string hedefDil)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new ArgumentException("Lütfen çevrilecek bir metin girin.");
        if (metin.Length > 500)
            throw new ArgumentException("Metin en fazla 500 karakter olabilir.");
        if (kaynakDil == hedefDil)
            throw new ArgumentException("Kaynak ve hedef dil aynı olamaz.");

        string langpair = Uri.EscapeDataString($"{kaynakDil}|{hedefDil}");
        string url = $"{TabanAdres}?q={Uri.EscapeDataString(metin)}&langpair={langpair}";

        try
        {
            using HttpResponseMessage cevap = await _http.GetAsync(url);
            cevap.EnsureSuccessStatusCode();

            string json = await cevap.Content.ReadAsStringAsync();
            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement kok = doc.RootElement;

            JsonElement durumEl = kok.GetProperty("responseStatus");
            int durum = durumEl.ValueKind == JsonValueKind.Number
                ? durumEl.GetInt32()
                : int.TryParse(durumEl.GetString(), out int d) ? d : 0;

            if (durum != 200)
            {
                string detay = kok.TryGetProperty("responseDetails", out JsonElement det)
                    ? det.GetString() ?? "" : "";
                throw new CeviriHatasi($"Servis hata döndürdü ({durum}). {detay}");
            }

            return kok.GetProperty("responseData")
                      .GetProperty("translatedText")
                      .GetString() ?? "";
        }
        catch (HttpRequestException ex)
        {
            throw new CeviriHatasi("İnternet bağlantısı yok ya da sunucuya ulaşılamıyor.", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new CeviriHatasi("İstek zaman aşımına uğradı. Daha sonra tekrar deneyin.", ex);
        }
        catch (JsonException ex)
        {
            throw new CeviriHatasi("Servisten gelen cevap çözümlenemedi.", ex);
        }
    }
}