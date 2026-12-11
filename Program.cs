namespace WebRake;

using System;
using System.Configuration;
using Settings;
using log4net;

public class Program
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(Program));
    public static void Main(string[] args)
    {
        log4net.Config.XmlConfigurator.Configure();

        try
        { 
            var userSettings = ConfigurationManager.GetSection(UserSettings.SectionName) as UserSettings;
            LogConfiguration(userSettings);
            var webrake = new WebRake(userSettings);
            webrake.Run();
        }
        catch (Exception ex)
        {
            Log.Error(ex);
        }
    }

    private static void LogConfiguration(UserSettings settings)
    {
        Log.Info($"Source.url: {settings?.Source?.Url}");
        Log.Info($"Source.query: {settings?.Source?.Query}");
        Log.Info($"Source.xpathcrawling: {settings?.Source?.XPathCrawling}");
        Log.Info($"Source.xpathcrawlingmeta: {settings?.Source?.XPathCrawlingMetadata}");
        Log.Info($"Source.followsequence: {settings?.Source?.FollowSequence}");
        Log.Info($"Target.directory: {settings?.Target?.Directory}");
    }
}
