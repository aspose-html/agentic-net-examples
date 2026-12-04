// Perform a one-line conversion from a supplied local SVG path to XPS using a custom stream provider for output.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.IO;

class MemoryStreamProvider : ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams { get; } = new List<MemoryStream>();

    public Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        return GetStream(name, extension);
    }

    public void ReleaseStream(Stream stream)
    {
        stream.Flush();
    }

    public void Dispose()
    {
        for (int i = Streams.Count - 1; i >= 0; i--)
        {
            Streams[i].Dispose();
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Input SVG file path
            string svgPath = "sample.svg";
            // Ensure a minimal SVG file exists
            if (!File.Exists(svgPath))
            {
                string minimalSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""100"" height=""100""><rect width=""100"" height=""100"" fill=""red""/></svg>";
                File.WriteAllText(svgPath, minimalSvg);
            }

            // Read SVG content
            string svgContent = File.ReadAllText(svgPath);
            // Base URI (can be empty if not needed)
            string baseUri = "";

            // XPS save options
            var options = new Aspose.Html.Saving.XpsSaveOptions();

            // Convert SVG to XPS using a custom stream provider
            using (var provider = new MemoryStreamProvider())
            {
                Aspose.Html.Converters.Converter.ConvertSVG(svgContent, baseUri, options, provider);
                // Retrieve the generated XPS stream
                var xpsStream = provider.Streams[0];
                xpsStream.Position = 0;
                // Save to a file for demonstration
                string outputPath = "output.xps";
                using (var fileStream = File.Create(outputPath))
                {
                    xpsStream.CopyTo(fileStream);
                }
                Console.WriteLine($"SVG has been converted to XPS and saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}