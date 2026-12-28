using System.Collections.Generic;

using Engine.Core.Settings;
using Engine.Core.Settings.Attributes;

namespace Engine.MonoGame.Input
{
    public class InputSettings : Settings
    {
        [RegisterSetting(nameof(VerticalScrollThreshold))]
        public float VerticalScrollThreshold { get; set; }

        [RegisterSetting(nameof(VerticalScrollDelta))]
        public float VerticalScrollDelta { get; set; }

        [RegisterSetting(nameof(HorizontalScrollThreshold))]
        public float HorizontalScrollThreshold { get; set; }

        [RegisterSetting(nameof(HorizontalScrollDelta))]
        public float HorizontalScrollDelta { get; set; }

        [RegisterSetting(nameof(TriggerTreshold))]
        public float TriggerTreshold { get; set; }

        [RegisterSetting(nameof(ThumbstickThreshold))]
        public float ThumbstickThreshold { get; set; }

        [RegisterSetting(nameof(KeyboardLayoutCode))]
        public string KeyboardLayoutCode { get; set; }

        public InputSettings()
        {

        }
    }

    public class InputSettingsSection : SettingsSection<InputSettings>
    {
        public override string Key => "input";
        protected override InputSettings CreateDefault() => new();
        public override IEnumerable<SettingsValidationResult> Validate(InputSettings settings)
        {
            yield break;
        }
    }
}
