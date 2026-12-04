// Use a rendering device to convert SVG directly to PNG, writing the image data to a memory stream.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.IO;

sealed class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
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
        var ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(Stream stream)
    {
        // No action needed for in-memory streams
    }

    public void Dispose()
    {
        foreach (var ms in Streams)
        {
            ms.Dispose();
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a simple SVG content and write it to a temporary file
            string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <rect width='200' height='200' fill='lightblue'/>
  <circle cx='100' cy='100' r='80' fill='orange'/>
</svg>";
            string tempSvgPath = Path.Combine(Path.GetTempPath(), "sample.svg");
            File.WriteAllText(tempSvgPath, svgContent);

            // Create the in-memory stream provider
            var provider = new MemoryStreamProvider();

            // Configure image save options for PNG format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Convert SVG to PNG using the provider
            Aspose.Html.Converters.Converter.ConvertSVG(tempSvgPath, options, provider);

            // Access the generated PNG data
            if (provider.Streams.Count > 0)
            {
                var pngStream = provider.Streams[0];
                pngStream.Position = 0;

                // For demonstration, write the PNG to a file
                string outputPngPath = Path.Combine(Path.GetTempPath(), "output.png");
                using (var fileStream = File.Create(outputPngPath))
                {
                    pngStream.CopyTo(fileStream);
                }

                Console.WriteLine($"SVG has been converted to PNG. Output saved to: {outputPngPath}");
                Console.WriteLine($"PNG size (bytes): {pngStream.Length}");
            }
            else
            {
                Console.WriteLine("No PNG data was generated.");
            }

            // Clean up temporary SVG file
            if (File.Exists(tempSvgPath))
            {
                File.Delete(tempSvgPath);
            }

            provider.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}