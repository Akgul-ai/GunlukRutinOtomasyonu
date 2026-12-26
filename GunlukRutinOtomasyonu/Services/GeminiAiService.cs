using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using GunlukRutinOtomasyonu.Models;

namespace GunlukRutinOtomasyonu.Services
{
    public class GeminiAiService
    {
        private readonly string _apiKey;
        private static readonly HttpClient _httpClient = new HttpClient();

        public GeminiAiService()
        {
            // API anahtarını güvenli şekilde App.config dosyasından okur
            _apiKey = ConfigurationManager.AppSettings["GeminiApiKey"];
        }

        public async Task<string> GunlukAnalizVeOneriGetirAsync(List<Aliskanlik> aliskanliklar)
        {
            if (aliskanliklar == null || aliskanliklar.Count == 0)
                return "Henüz kayıtlı alışkanlığın yok. Önce birkaç rutin ekleyerek başlayabilirsin!";

            int toplam = aliskanliklar.Count;
            int tamamlanan = aliskanliklar.Count(a => a.BugunTamamlandiMi);
            double basariOrani = Math.Round((double)tamamlanan / toplam * 100, 1);

            string listeMetni = string.Join(", ", aliskanliklar.Select(a =>
                $"{a.Baslik} ({a.Kategori} - Saat {a.HedefSaat:hh\\:mm} - {(a.BugunTamamlandiMi ? "Tamamlandı" : "Bekliyor")})"));

            // Eğer App.config içinde henüz gerçek bir Gemini API Key girilmemişse yerel akıllı analiz üretir
            if (string.IsNullOrWhiteSpace(_apiKey) || _apiKey == "BURAYA_GEMINI_API_KEY_GELECEK")
            {
                var bekleyen = aliskanliklar.FirstOrDefault(a => !a.BugunTamamlandiMi);
                string oneri = bekleyen != null
                    ? $"Sıradaki hedefin olan '{bekleyen.Baslik}' ({bekleyen.HedefSaat:hh\\:mm}) için kısa bir mola verip odaklanabilirsin."
                    : "Bugünkü tüm hedeflerini bitirdin! Yarın için yeni bir kişisel gelişim rutini ekleyebilirsin.";

                return $"[Yerel AI Özeti - Tamamlanma: %{basariOrani} ({tamamlanan}/{toplam})]\n\n" +
                       $"• Durum Analizi: Bugün {toplam} alışkanlıktan {tamamlanan} tanesini tamamladın.\n" +
                       $"• Akıllı Öneri: {oneri}\n\n" +
                       "(Not: Canlı Gemini bulut analizi için App.config dosyasına GeminiApiKey ekleyebilirsin.)";
            }

            try
            {
                string prompt = $"Sen bir günlük rutin ve alışkanlık koçusun. Kullanıcının bugünkü alışkanlıkları: {listeMetni}. " +
                                $"Başarı oranı: %{basariOrani}. Türkçe olarak en fazla 3 kısa madde halinde bugünü değerlendir ve eksik kalan saat/kategori için somut bir öneri ver.";

                string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent?key={_apiKey}";
                string jsonBody = $"{{\"contents\":[{{\"parts\":[{{\"text\":\"{EscapeJson(prompt)}\"}}]}} ]}}";

                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await _httpClient.PostAsync(url, content);
                string responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return $"AI servisi yanıt vermedi (Kod: {response.StatusCode}).";

                // JSON içinden "text" alanını ayıkla
                int textIndex = responseText.IndexOf("\"text\":");
                if (textIndex != -1)
                {
                    int start = responseText.IndexOf("\"", textIndex + 7) + 1;
                    int end = responseText.IndexOf("\"", start);
                    while (end > 0 && responseText[end - 1] == '\\')
                        end = responseText.IndexOf("\"", end + 1);

                    if (start > 0 && end > start)
                    {
                        return responseText.Substring(start, end - start)
                            .Replace("\\n", Environment.NewLine)
                            .Replace("\\\"", "\"");
                    }
                }

                return "AI yanıtı işlenemedi.";
            }
            catch (Exception ex)
            {
                return "AI bağlantısı sırasında hata oluştu: " + ex.Message;
            }
        }

        private string EscapeJson(string text)
        {
            return text.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", " ").Replace("\n", " ");
     
        }
        public async System.Threading.Tasks.Task<string> OzelSoruSorAsync(string kullaniciSorusu, System.Collections.Generic.List<Models.Aliskanlik> aliskanliklar)
        {
            string apiKey = System.Configuration.ConfigurationManager.AppSettings["GeminiApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
                return "Hata: App.config dosyasında GeminiApiKey bulunamadı.";

            // Kullanıcının mevcut alışkanlık özetini hazırla
            var ozet = new System.Text.StringBuilder();
            foreach (var a in aliskanliklar)
            {
                string durum = a.BugunTamamlandiMi ? "Tamamlandı" : "Bekliyor";
                ozet.AppendLine($"- {a.Baslik} ({a.Kategori}, Hedef: {a.HedefSaat:hh\\:mm}, Durum: {durum})");
            }

            string prompt = $@"Sen 'RutinPro' adlı uygulamanın samimi, motive edici ve pratik Türkçe AI Koçusun.
Kullanıcının bugünkü alışkanlık listesi:
{ozet}

Kullanıcının sana sorusu:
""{kullaniciSorusu}""

Lütfen kullanıcının mevcut alışkanlıklarını dikkate alarak doğrudan sorusuna yönelik net, uygulanabilir ve motive edici bir öneri ver. Gereksiz uzatma, maddeler halinde temiz yaz.";

            string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent?key={apiKey}";

            // JSON karakter kaçışlarını güvenli hale getir
            string safePrompt = prompt.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", "\\n");
            string jsonBody = $"{{\"contents\":[{{\"parts\":[{{\"text\":\"{safePrompt}\"}}]}}]}}";

            try
            {
                using (var client = new System.Net.Http.HttpClient())
                {
                    var content = new System.Net.Http.StringContent(jsonBody, System.Text.Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(url, content);
                    string responseText = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                        return $"AI yanıt veremedi (Kod: {(int)response.StatusCode}).";

                    // Basit ve ek paket gerektirmeyen JSON metin ayıklama
                    int idx = responseText.IndexOf("\"text\": \"");
                    if (idx >= 0)
                    {
                        idx += 9;
                        int endIdx = responseText.IndexOf("\"", idx);
                        if (endIdx > idx)
                        {
                            string yanit = responseText.Substring(idx, endIdx - idx);
                            return yanit.Replace("\\n", "\r\n").Replace("\\\"", "\"");
                        }
                    }
                    return "AI yanıtı işlenemedi.";
                }
            }
            catch (Exception ex)
            {
                return "AI bağlantısı sırasında hata oluştu: " + ex.Message;
            }
        }
    }
}
