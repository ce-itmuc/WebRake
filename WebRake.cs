namespace WebRake;

using log4net;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Xml;
using Settings;

public class WebRake(UserSettings userSettings)
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(WebRake));
    private readonly UserSettings _userSettings = userSettings ?? throw new ArgumentNullException(nameof(userSettings));
    private readonly Storage _storage = new(userSettings);

    public void Run()
    {
        ValidateConfiguration();
        foreach (var url in _userSettings.Source.GetComposedUrls())
        {
            FollowPage(new WebMetadataNode(url), 0);
        }
    }

    private void FollowPage(WebMetadataNode node, int queryLevel)
    {
        try
        {
            var document = WebLoader.LoadPage(node.Url);
            var follow = _userSettings.Source.GetFollowSequence(queryLevel);

            if (follow == null)
            {
                _storage.SavePage(document, node);
                return;
            }

            var traceNodes = EvaluateMetadata(document, node, follow, queryLevel);
            foreach (var traceNode in traceNodes)
            {
                FollowPage(traceNode, queryLevel + 1);
            }
        }
        catch (Exception ex)
        {
            Log.Error($"Error processing URL {node.Url}: {ex}");
        }
    }

    private List<WebMetadataNode> EvaluateMetadata(XmlDocument document, WebMetadataNode parentDataNode, string followIdentifier, int queryLevel)
    {
        var results = new List<WebMetadataNode>();

        var crawlingNode = _userSettings.Source.GetXPathCrawling(queryLevel);
        if (crawlingNode == null)
        {
            throw new Exception("Inconsistent application configuration: missing follow-up node to crawl further in page");
        }

        var resultNodes = document.SelectNodes(crawlingNode);
        if (resultNodes == null)
        {
            return results;
        }

        foreach (XmlNode resultNode in resultNodes)
        {
            var newDataNode = (WebMetadataNode)parentDataNode.Clone();

            foreach (var metaDefinition in _userSettings.Source.GetMetadataDefinitions(queryLevel))
            {
                var xpathQuery = metaDefinition.Value;

                var rejectAdditionalResults = false;
                if (xpathQuery.EndsWith('.'))
                {
                    xpathQuery = xpathQuery[..^1];
                    rejectAdditionalResults = true;
                }

                var metaContents = resultNode.SelectNodes(xpathQuery);

                if (metaContents == null)
                {
                    continue;
                }

                foreach (XmlNode metaContent in metaContents)
                {
                    if (string.IsNullOrWhiteSpace(metaContent?.InnerText))
                    {
                        continue;
                    }

                    newDataNode.Metadata.Add(new KeyValuePair<string, string>(metaDefinition.Key, metaContent.InnerText));

                    if (rejectAdditionalResults)
                    {
                        break;
                    }
                }
            }

            foreach (var metadata in newDataNode.Metadata)
            {
                var newUrlFound = false;

                if (metadata.Key.Equals(followIdentifier))
                {
                    var resolvedUrl = new Uri(new Uri(parentDataNode.Url, UriKind.Absolute), metadata.Value);
                    if (resolvedUrl.Scheme != Uri.UriSchemeHttp && resolvedUrl.Scheme != Uri.UriSchemeHttps)
                    {
                        throw new InvalidOperationException($"Unsupported URL scheme: {resolvedUrl.Scheme}");
                    }
                    newDataNode.Url = resolvedUrl.AbsoluteUri;
                    newUrlFound = true;
                }

                if (newUrlFound)
                {
                    results.Add((WebMetadataNode)newDataNode.Clone());
                }
            }
        }

        return results;
    }

    private void ValidateConfiguration()
    {
        var source = _userSettings.Source ?? throw new ConfigurationErrorsException("Source configuration is missing.");
        if (string.IsNullOrWhiteSpace(source.Url))
        {
            throw new ConfigurationErrorsException("Source URL is missing.");
        }

        if (string.IsNullOrWhiteSpace(_userSettings.Target?.Directory))
        {
            throw new ConfigurationErrorsException("Target directory is missing.");
        }

        foreach (var url in source.GetComposedUrls())
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                throw new ConfigurationErrorsException($"Invalid HTTP(S) source URL: {url}");
            }
        }

        for (var level = 0; source.GetFollowSequence(level) is { } follow; level++)
        {
            if (string.IsNullOrWhiteSpace(source.GetXPathCrawling(level)))
            {
                throw new ConfigurationErrorsException($"Missing crawling XPath at level {level}.");
            }

            var definitions = source.GetMetadataDefinitions(level);
            if (definitions == null || definitions.All(definition => definition.Key != follow))
            {
                throw new ConfigurationErrorsException($"Missing metadata definition for '{follow}' at level {level}.");
            }
        }
    }
}
