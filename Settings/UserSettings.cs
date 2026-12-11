namespace WebRake.Settings;

using System.Configuration;

public class UserSettings : ConfigurationSection
{
    public const string SectionName = "UserSettings";

    [ConfigurationProperty("Source")]
    public Source Source => base[nameof(Source)] as Source;

    [ConfigurationProperty("Target")]
    public Target Target => base[nameof(Target)] as Target;
}
