using System.Reflection;

using Semver;

namespace Engine.Runtime
{
    public static class RuntimeUtils
    {
        public static SemVersion? GetVersion(this Assembly assembly)
        {
            string? rawValue = assembly
                .GetCustomAttributes<AssemblyMetadataAttribute>()
                .FirstOrDefault(attr => attr.Key == "SemVersion")?
                .Value;

            if (SemVersion.TryParse(rawValue, SemVersionStyles.Strict, out SemVersion? version))
            {
                return version;
            }

            return null;
        }
    }
}
