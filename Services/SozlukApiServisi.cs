using System.Net;
using System.Text;
using System.Text.Json;
using SozlukVeCeviri.Models;

namespace SozlukVeCeviri.Services
{
    public class SozlukApiServisi
    {
        private readonly HttpClient _istemci;
        private const string ServisAdresi = "https://api.mymemory.translated.net/get";

        public SozlukApiServisi()
        {
            _istemci = new HttpClient { Timeout = TimeSpan.FromSeconds(12) };
            _istemci.DefaultRequestHeaders.UserAgent.ParseAdd("SozlukVeCeviriApp/1.0");
        }

        public List<DilOgesi> DilleriListele() => new()
        {
            new("tr", "Türkçe"), new("en", "İngilizce"), new("de", "Almanca"),
            new("fr", "Fransızca"), new("es", "İspanyolca"), new("it", "İtalyanca"),
            new("ru", "Rusça"), new("ar", "Arapça"), new("pt", "Portekizce"), new("ja", "Japonca")
        };

        public async Task<string> MetinCevirAsync(string girdi, string kaynakKod, string hedefKod)
        {
            if (string.IsNullOrWhiteSpace(girdi))
                throw new ArgumentException("Çeviri yapmak için önce bir kelime veya cümle yazmalısınız.");
            if (string.Equals(kaynakKod, hedefKod, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Kaynak dil ile hedef dil birbirinden farklı olmalıdır.");

            string duzenliMetin = girdi.Trim();
            int baytSayisi = Encoding.UTF8.GetByteCount(duzenliMetin);
            if (baytSayisi > 500)
                throw new ArgumentException($"Girilen metin 500 bayt sınırını aşıyor ({baytSayisi} bayt).");

            string istekAdresi = $"{ServisAdresi}?q={Uri.EscapeDataString(duzenliMetin)}&langpair={kaynakKod}|{hedefKod}";

            try
            {
                using HttpResponseMessage cevap = await _istemci.GetAsync(istekAdresi);
                string hamJson = await cevap.Content.ReadAsStringAsync();

                if (!cevap.IsSuccessStatusCode)
                    throw new Exception($"Sunucu HTTP {(int)cevap.StatusCode} hata kodu döndürdü.");

                using JsonDocument jsonBelgesi = JsonDocument.Parse(hamJson);
                JsonElement kok = jsonBelgesi.RootElement;

                if (kok.TryGetProperty("responseStatus", out JsonElement durum))
                {
                    string kod = durum.ValueKind == JsonValueKind.Number
                        ? durum.GetInt32().ToString()
                        : durum.GetString() ?? "200";
                    if (kod != "200")
                    {
                        string aciklama = kok.TryGetProperty("responseDetails", out JsonElement det)
                            ? det.GetString() ?? "Servis hatası." : "Servis hatası.";
                        throw new Exception($"Çeviri servisi hatası ({kod}): {aciklama}");
                    }
                }

                if (kok.TryGetProperty("responseData", out JsonElement veri) &&
                    veri.TryGetProperty("translatedText", out JsonElement sonucAlani))
                {
                    string? ceviriMetni = sonucAlani.GetString();
                    if (string.IsNullOrWhiteSpace(ceviriMetni))
                        throw new Exception("API servisinden boş sonuç döndü.");
                    return WebUtility.HtmlDecode(ceviriMetni);
                }

                throw new Exception("Sunucu yanıtı beklenen JSON formatında değil.");
            }
            catch (HttpRequestException)
            {
                throw new Exception("İnternet bağlantısı bulunamadı. Ağ ayarlarınızı kontrol edip tekrar deneyin.");
            }
            catch (TaskCanceledException)
            {
                throw new Exception("Sunucu yanıt süresi doldu (zaman aşımı). Lütfen tekrar deneyin.");
            }
            catch (JsonException)
            {
                throw new Exception("API yanıtındaki JSON verisi okunamadı.");
            }
        }
    }
}
