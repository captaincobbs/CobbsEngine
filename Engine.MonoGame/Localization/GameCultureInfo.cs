using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Engine.MonoGame.Localization
{
    public sealed class GameCultureInfo
    {
        /// <summary>Specific Culture Info ID of the Culture, must be a valid .NET Culture name.</summary>
        public string? ID { get; set; } = null;
        /// <summary>Neutral Culture Info ID of the language, must be a valid .NET Neutral Culture name.</summary>
        public string? LanguageID { get; set; } = null;
        /// <summary>Fallback language ID if first choice is not available, must be a valid .NET Neutral Culture name.</summary>
        public string? FallbackLanguageID { get; set; }
        /// <summary>List of culture info IDs that default to using this culture, all must be valid .NET Culture names.</summary>
        public string[] DefaultCultures { get; set; } = [];

        // Conventions
        public bool RightToLeft { get; set; } = false;
        public string DecimalSeparator { get; set; } = ".";
        public string GroupSeparator { get; set; } = ",";
        public string NegativeSign { get; set; } = "-";
        public string PercentFormat { get; set; } = "%{0}";

        public string CurrencyFormat { get; set; } = "${0:F2}"; // $2.00, 2 decimal signs
        public MeasurementSystem MeasurementSystem { get; set; } = MeasurementSystem.Metric;

        // Display
        public string[] FontPaths { get; set; } = [];

        /// <summary>Multiplier applied to default text size</summary>
        public float TextSizeModifier { get; set; } = 1f;
    }
}
