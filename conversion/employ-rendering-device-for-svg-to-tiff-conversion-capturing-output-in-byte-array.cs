// Employ a rendering device for SVG to TIFF conversion, capturing the output in a byte array.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal SVG file
            string svgPath = "sample.svg";
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <rect width='200' height='200' fill='lightblue'/>
  <circle cx='100' cy='100' r='80' fill='orange'/>
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Load SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

            // Configure image save options for TIFF
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            options.Compression = Aspose.Html.Rendering.Image.Compression.None;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // In‑memory stream provider
            MemoryStreamProvider provider = new MemoryStreamProvider();

            // Convert SVG to TIFF in memory
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, provider);

            // Retrieve the generated TIFF bytes
            if (provider.Streams.Count > 0)
            {
                // Ensure the stream is ready for reading
                provider.Streams[0].Position = 0;
                byte[] tiffBytes = provider.Streams[0].ToArray();
                Console.WriteLine($"TIFF image generated in memory, size: {tiffBytes.Length} bytes");
            }
            else
            {
                Console.WriteLine("No TIFF data was generated.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

// In‑memory stream provider implementation
class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public IReadOnlyList<MemoryStream> Streams => _streams;

    public Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(Stream stream)
    {
        // No action needed; streams are retained for later access
    }

    public void Dispose()
    {
        foreach (var ms in _streams)
        {
            ms.Dispose();
        }
        _streams.Clear();
    }
}