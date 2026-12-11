namespace WebRake.Settings;

using System.Collections.Generic;
using System.Configuration;
using System.Linq;

public class Source : ConfigurationElement
{
    private const char SequenceSplitSymbol = ';';
    private const char SubSequenceSplitSymbol = ',';
    private const char KvpSplitSymbol = ':';

    [ConfigurationProperty("url")]
    public string Url => base["url"] as string;

    [ConfigurationProperty("query")]
    public string Query => base["query"] as string;

    [ConfigurationProperty("xpathcrawling")]
    public string XPathCrawling => base["xpathcrawling"] as string;

    [ConfigurationProperty("xpathcrawlingmeta")]
    public string XPathCrawlingMetadata => base["xpathcrawlingmeta"] as string;

    [ConfigurationProperty("followsequence")]
    public string FollowSequence => base["followsequence"] as string;

    public IEnumerable<string> GetComposedUrls()
    {
        var baseUrl = Url;
        var queries = SplitSequence(Query);

        if (baseUrl.Contains("{query}") && queries.Count == 0)
        {
            yield return baseUrl.Replace("{query}", string.Empty);
            yield break;
        }

        if (baseUrl.Contains("{query}") && queries.Count > 0)
        {
            foreach (var query in queries)
            {
                yield return baseUrl.Replace("{query}", query);
            }
        }
        else
        {
            yield return baseUrl;
        }
    }

    public string GetFollowSequence(int queryLevel)
    {
        var followSequence = SplitSequence(FollowSequence);

        return queryLevel >= followSequence.Count ? null : followSequence[queryLevel];
    }

    public IList<KeyValuePair<string, string>> GetMetadataDefinitions(int queryLevel)
    {
        var xpathCrawlingMetadata = SplitKvpSequence(XPathCrawlingMetadata);

        return queryLevel >= xpathCrawlingMetadata.Count ? null : xpathCrawlingMetadata[queryLevel];
    }

    public string GetXPathCrawling(int queryLevel)
    {
        var xpathCrawling = SplitSequence(XPathCrawling);

        return queryLevel >= xpathCrawling.Count ? null : xpathCrawling[queryLevel];
    }

    private static List<string> SplitSequence(string content, char separator = SequenceSplitSymbol)
    {
        var sequence = new List<string>();
        if (string.IsNullOrWhiteSpace(content))
        {
            return sequence;
        }

        return [.. content.Split(separator).Select(value => value.Trim())
            .Where(value => !string.IsNullOrWhiteSpace(value))];
    }

    private static List<IList<KeyValuePair<string, string>>> SplitKvpSequence(string content)
    {
        return [.. SplitSequence(content)
            .Select<string, IList<KeyValuePair<string, string>>>(element => [.. SplitSequence(element, SubSequenceSplitSymbol)
                .Select(kvp => kvp.Split(KvpSplitSymbol))
                .Where(parts => parts.Length == 2)
                .Select(parts => new KeyValuePair<string, string>(parts[0].Trim(), parts[1].Trim()))
                .Where(pair => !string.IsNullOrWhiteSpace(pair.Key) && !string.IsNullOrWhiteSpace(pair.Value))])];
    }
}
