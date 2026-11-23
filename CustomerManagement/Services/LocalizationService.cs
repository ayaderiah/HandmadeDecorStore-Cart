using System.Text.Json;

namespace CustomerManagement.Services
{
    public class LocalizationService
    {
        private readonly IWebHostEnvironment _env;
        private Dictionary<string, string> _translations = new();

        public string CurrentLang { get; private set; } = "en";
        public bool IsRtl => CurrentLang == "ar";
        public string Direction => IsRtl ? "rtl" : "ltr";

        public event Action? OnLanguageChanged;

        public LocalizationService(IWebHostEnvironment env)
        {
            _env = env;
            LoadLanguage("en");
        }

        public void SetLanguage(string lang)
        {
            if (CurrentLang == lang) return;
            LoadLanguage(lang);
            OnLanguageChanged?.Invoke();
        }

        private void LoadLanguage(string lang)
        {
            CurrentLang = lang;
            var filePath = Path.Combine(_env.ContentRootPath, "Resources", $"{lang}.json");
            if (File.Exists(filePath))
            {
                var json = File.ReadAllText(filePath);
                _translations = JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new();
            }
        }

        public string this[string key] => _translations.TryGetValue(key, out var val) ? val : key;

        public string GetLocalized(string ar, string en, string fr) => CurrentLang switch
        {
            "ar" => string.IsNullOrWhiteSpace(ar) ? en : ar,
            "fr" => string.IsNullOrWhiteSpace(fr) ? en : fr,
            _ => en
        };
    }
}
