namespace WebRake;

using log4net;
using System;
using System.IO;
using System.Linq;
using System.Xml;
using Settings;

internal class Storage(UserSettings userSettings)
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(WebRake));
    private readonly UserSettings _userSettings = userSettings ?? throw new ArgumentNullException(nameof(userSettings));
    private bool _baseDirectoryCreated;

    internal void SavePage(XmlDocument document, WebMetadataNode node)
    {
        var basePath = _userSettings.Target.Directory;
        if (string.IsNullOrWhiteSpace(basePath))
        {
            throw new InvalidOperationException("Target directory not set in user settings");
        }

        if (!_baseDirectoryCreated)
        {
            try
            {
                if (!Directory.Exists(basePath))
                {
                    Directory.CreateDirectory(basePath);
                    Log.Info($"Create directory: {basePath}");
                }
            }
            catch (Exception ex)
            {
                Log.Error($"{ex}");
                Log.Error($"Cannot create directory and aborting complete sequence: {basePath}");
                throw;
            }
            _baseDirectoryCreated = true;
        }

        string documentFullPath;
        string folderName;
        try
        {

            var documentNameOffset = node.Url.LastIndexOf('/');
            var documentName = node.Url[(documentNameOffset + 1)..];
            var folderSearchString = node.Url[..documentNameOffset];
            var folderNameOffset = folderSearchString.LastIndexOf('/');
            var urlFolderName = folderSearchString[(folderNameOffset + 1)..];

            folderName = Path.Combine(basePath, urlFolderName);
            documentFullPath = Path.Combine(folderName, documentName);
        }
        catch (Exception ex)
        {
            Log.Error($"{ex}");
            Log.Error($"Error parsing target paths: {node.Url}");
            return;
        }

        try
        {
            if (!Directory.Exists(folderName))
            {
                Directory.CreateDirectory(folderName);
                Log.Info($"Create directory: {folderName}");
            }
        }
        catch (Exception ex)
        {
            Log.Error($"{ex}");
            Log.Error($"Cannot create directory and aborting document: {folderName}");
            return;
        }

        try
        {
            document.Save(documentFullPath);
            Log.Info($"Saved document: {documentFullPath}");
            SaveMetadata(documentFullPath + ".metadata", node);
            Log.Info($"Saved document: {documentFullPath}.metadata");
        }
        catch (Exception ex)
        {
            Log.Error($"{ex}");
            Log.Error($"Cannot save document: {documentFullPath}");
        }
    }

    private static void SaveMetadata(string fullPath, WebMetadataNode node)
    {
        if (node.Metadata.Count == 0)
        {
            return;
        }

        var content = string.Concat(node.Metadata.Select(kvp => kvp.Key + ": " + kvp.Value + Environment.NewLine));
            
        File.WriteAllText(fullPath, content);
    }
}
