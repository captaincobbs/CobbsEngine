namespace Engine.Core.Settings
{
    public record SettingsValidationResult(string Key, string Message, bool IsError = true);
}
