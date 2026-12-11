namespace WebRake.Settings;

using System.Configuration;

public class Target : ConfigurationElement
{
    [ConfigurationProperty("directory")]
    public string Directory => base["directory"] as string;
}
