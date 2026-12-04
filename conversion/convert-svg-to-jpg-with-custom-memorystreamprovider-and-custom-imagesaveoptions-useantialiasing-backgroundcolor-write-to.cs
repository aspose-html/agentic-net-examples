// Convert an SVG file to JPG using custom MemoryStreamProvider with custom ImageSaveOptions (UseAntialiasing, BackgroundColor) and write to file.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

class MemoryStreamProvider : ICreateStreamProvider, IDisposable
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
        // No action needed; keep streams for later use.
        stream.Flush();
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

class Program
{
    static void Main()
    {
        try
        {
            // Input SVG file path and output JPG file path
            string svgPath = "sample.svg";
            string outputPath = "output.jpg";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(svgPath))
            {
                string minimalSvg = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <rect width='200' height='200' fill='lightblue'/>
  <circle cx='100' cy='100' r='80' fill='orange'/>
</svg>";
                File.WriteAllText(svgPath, minimalSvg);
            }

            // Read SVG content
            string svgContent = File.ReadAllText(svgPath);

            // Configure image save options
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.UseAntialiasing = true;
            options.BackgroundColor = System.Drawing.Color.White;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // Create custom memory stream provider
            using var provider = new MemoryStreamProvider();

            // Convert SVG to JPEG using the provider
            Aspose.Html.Converters.Converter.ConvertSVG(svgContent, "about:blank", options, provider);

            // Retrieve the generated JPEG stream and write to file
            if (provider.Streams.Count > 0)
            {
                using (var outputFile = File.Create(outputPath))
                {
                    var jpegStream = provider.Streams[0];
                    jpegStream.Position = 0;
                    jpegStream.CopyTo(outputFile);
                }

                Console.WriteLine($"SVG has been converted to JPEG and saved to '{outputPath}'.");
            }
            else
            {
                Console.WriteLine("No output stream was generated.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}