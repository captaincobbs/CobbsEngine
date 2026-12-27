using System.Collections.Generic;

using Engine.Core.Settings;
using Engine.Core.Settings.Attributes;
using Engine.Core.Types.Json.Attributes;

namespace Engine.MonoGame.Setting
{
    public class DisplaySettings : Settings
    {
        [RegisterSetting(nameof(WindowMode))]
        public WindowMode WindowMode
        {
            get => Get<WindowMode>(nameof(WindowMode));
            set => this[nameof(WindowMode)] = value;
        }

        [RegisterSetting(nameof(TargetFPS), nullBehavior: SettingNullBehavior.Reject)]
        public FrameRate TargetFPS
        {
            get => Get<FrameRate>(nameof(TargetFPS));
            set => this[nameof(TargetFPS)] = value;
        }
    }

    public class DisplaySettingsSection : SettingsSection<DisplaySettings>
    {
        public override string Key => "display";
        protected override DisplaySettings CreateDefault()
        {
            return new()
            {
                WindowMode = WindowMode.Windowed,
                TargetFPS = new FrameRate.Fixed(60),
            };
        }

        public override IEnumerable<SettingsValidationResult> Validate(DisplaySettings settings)
        {
            yield break;
        }
    }

    public enum WindowMode
    {
        Windowed,
        Fullscreen,
        Borderless,
    }

    [JsonUnion]
    public abstract record FrameRate
    {
        [JsonUnionCase("unlimited")]
        public sealed record Unlimited : FrameRate;
        [JsonUnionCase]
        public sealed record Fixed(int Value) : FrameRate;
    }
}
