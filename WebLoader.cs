using System.IO;
using HtmlAgilityPack;

namespace WebRake;

using log4net;
using System;
using System.Net.Http;
using System.Xml;

internal class WebLoader
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(WebRake));
    private static readonly HttpClient Client = new();

    internal static XmlDocument LoadPage(string url)
    {
        var pageContent = Load(url);

        var xmlDocument = new XmlDocument();

        try
        {
            var htmlDocument = new HtmlDocument { OptionOutputAsXml = true };
            htmlDocument.LoadHtml(pageContent);
            
            using var output = new StringWriter();
            htmlDocument.Save(output);
            
            xmlDocument.LoadXml(output.ToString());
        }
        catch (Exception ex)
        {
            Log.Error($"Document is not valid XHTML: {ex}");
            throw;
        }

        return xmlDocument;
    }

    private static string Load(string url)
    {
        Log.Info($"Requesting content from URL: {url}");

        return Client.GetStringAsync(url).GetAwaiter().GetResult();
    }
}
