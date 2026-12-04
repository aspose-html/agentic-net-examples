// Render SVG to XPS with a rendering device, capturing the output stream for further processing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();
    private readonly List<IDisposable> _resources = new List<IDisposable>();

    public System.IO.Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        _resources.Add(ms);
        return ms;
    }

    public System.IO.Stream GetStream(string name, string extension, int page)
    {
        return GetStream(name, extension);
    }

    public void ReleaseStream(System.IO.Stream stream)
    {
        stream.Flush();
    }

    public void Dispose()
    {
        for (int i = _resources.Count - 1; i >= 0; i--)
        {
            _resources[i].Dispose();
        }
    }

    public IReadOnlyList<MemoryStream> Streams => _streams;
}

class Program
{
    static void Main()
    {
        try
        {
            // Sample SVG content
            string svgContent = @"<svg width='200' height='200' xmlns='http://www.w3.org/2000/svg'>
  <rect width='200' height='200' fill='lightblue'/>
  <circle cx='100' cy='100' r='80' fill='orange' stroke='black' stroke-width='2'/>
  <text x='100' y='115' font-size='30' text-anchor='middle' fill='black'>Demo</text>
</svg>";

            // Base URI (not used for this inline content)
            string baseUri = "about:blank";

            // XPS save options
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

            // Provider to capture the output stream in memory
            using (var provider = new MemoryStreamProvider())
            {
                // Convert SVG to XPS, writing to the provider streams
                Aspose.Html.Converters.Converter.ConvertSVG(svgContent, baseUri, options, provider);

                // Retrieve the generated XPS stream
                if (provider.Streams.Count > 0)
                {
                    var xpsStream = provider.Streams[0];
                    xpsStream.Position = 0;

                    // Example: save the XPS to a file for verification
                    string outputPath = "output.xps";
                    using (var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        xpsStream.CopyTo(fileStream);
                    }

                    Console.WriteLine($"SVG has been rendered to XPS and saved to '{outputPath}'.");
                }
                else
                {
                    Console.WriteLine("No XPS stream was generated.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}