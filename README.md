# WebRake

WebRake is a configurable web crawler for hierarchically structured XML and XHTML content. It follows links selected with XPath, collects metadata along the way, and saves the resulting documents and metadata to a local directory. Documents must be well-formed XML; arbitrary HTML pages are not supported.

## Requirements

The project requires the .NET 10 SDK to build and the .NET 10 runtime to run.

## Configuration

Configure the `UserSettings` section in `App.config` before starting the application. The supplied configuration contains empty values and must be adapted to the source and target.

```xml
<UserSettings>
  <Source
    url="https://example.com/index.xml"
    query=""
    xpathcrawling="//item"
    xpathcrawlingmeta="link:@href,title:title"
    followsequence="link" />
  <Target directory="output" />
</UserSettings>
```

In this example, each `item` node is inspected for a link in its `href` attribute and a title in its `title` child element. WebRake follows the link and saves the resulting XML document with the collected metadata. Relative links are resolved against the current document URL.

- `url`: Absolute HTTP or HTTPS start URL. Use `{query}` as a placeholder to generate multiple start URLs.
- `query`: Optional semicolon-separated values substituted into `{query}`. Values are inserted as provided and are not URL-encoded automatically. If no values are supplied, the placeholder is replaced with an empty string.
- `xpathcrawling`: XPath expressions selecting nodes to inspect, separated by semicolons for successive crawl levels.
- `xpathcrawlingmeta`: Metadata definitions for each crawl level, separated by semicolons. Within a level, use comma-separated `name:XPath` pairs. Each XPath is evaluated relative to a selected node. Append `.` to an XPath to keep only its first non-empty result.
- `followsequence`: Semicolon-separated metadata names identifying the links to follow at each level. Each level requires a corresponding crawling XPath and metadata definition.
- `directory`: Local output directory. Relative paths are resolved from the application's working directory.

The metadata configuration uses `;`, `,`, and `:` as separators; these characters cannot be used freely inside the corresponding expressions. When no follow sequence is configured, WebRake saves the start document directly.

## Build and run

```sh
dotnet build WebRake.sln
```

On Windows, start the built application with:

```powershell
.\bin\Debug\net10.0\WebRake.exe
```

WebRake uses the last part of the document URL as the file name and the preceding part as a subdirectory of the configured target directory. For example, `https://example.com/catalog/item.xml` is saved as `catalog/item.xml`. If metadata was collected, it is written alongside the document with `.metadata` appended to the file name. URLs that map to the same output path overwrite each other; URL parts containing invalid file-name characters may prevent a document from being saved. Logging is configured in `App.config`.

At startup, WebRake logs the crawl configuration parameters at INFO level. These can contain sensitive values, for example in URLs or queries; protect the resulting logs accordingly.

## License

This project is licensed under the **Apache License 2.0**. See [LICENSE](LICENSE) for the full license text.
