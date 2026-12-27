using System.Drawing;

using Engine.Core.Settings.Attributes;

using static Engine.Core.Diagnostics;

namespace Engine.Core.Settings
{
    public class DiagnosticsSettings : Settings
    {
        [RegisterSetting(nameof(MirroredTypes), serializeDefault: false)]
        public HashSet<MessageType> MirroredTypes { get; set; }

        [RegisterSetting(nameof(TypeColors), serializeDefault: false)]
        public Dictionary<MessageType, Color> TypeColors { get; set; }

        public DiagnosticsSettings()
        {
            MirroredTypes =
            [
                MessageType.Message,
                MessageType.Warning,
                MessageType.Error,
                MessageType.Exception,
                MessageType.Debug,
            ];

            TypeColors = new(Diagnostics.TypeColors);
        }
    }

    public class DiagnosticsSettingsSection : SettingsSection<DiagnosticsSettings>
    {
        public override string Key => "diagnostics";

        protected override DiagnosticsSettings CreateDefault() => new();

        public override IEnumerable<SettingsValidationResult> Validate(DiagnosticsSettings settings)
        {
            yield break;
        }
    }
}
