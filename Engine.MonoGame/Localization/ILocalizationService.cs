using System.Globalization;
using System.Threading.Tasks;

using Engine.Core.Services;

namespace Engine.MonoGame.Localization
{
    public interface ILocalizationService : IService
    {
        public CultureInfo CultureInfo { get; }
        public string CurrentLanguage { get; }

        public string Localize(string key, string? languageCode = null);

        public void LoadLocalization(string filePath, string languageCode);
        public void LoadCultureInfo(string filePath);

        public void UnregisterLocalization(string filePath);

        public bool HasLanguage(string languageCode);
        public bool HasKey(string key, string? languageCode = null);
    }
}
