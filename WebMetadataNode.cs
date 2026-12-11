namespace WebRake;

using System;
using System.Collections.Generic;

public class WebMetadataNode(string url) : ICloneable
{
    private string _url = url ?? throw new ArgumentNullException(nameof(url));

    public string Url
    {
        get => _url;
        set => _url = value ?? throw new ArgumentNullException(nameof(value));
    }

    public IList<KeyValuePair<string, string>> Metadata { get; } = new List<KeyValuePair<string, string>>();

    public object Clone()
    {
        var clone = new WebMetadataNode(_url);

        foreach (var kvp in Metadata)
        {
            clone.Metadata.Add(kvp);
        }

        return clone;
    }

    public override string ToString()
    {
        return $"{nameof(WebMetadataNode)}: {_url}";
    }
}
