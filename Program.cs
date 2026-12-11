namespace WebRake;

using System;
using System.Configuration;
using Settings;
using log4net;

public class Program
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(Program));
    private static readonly UserSettings UserSettings = ConfigurationManager.GetSection(UserSettings.SectionName) as UserSettings;

    public static void Main(string[] args)
    {
        log4net.Config.XmlConfigurator.Configure();

        try
        { 
            var webrake = new WebRake(UserSettings);
            webrake.Run();
        }
        catch (Exception ex)
        {
            Log.Error(ex);
        }
    }
}
