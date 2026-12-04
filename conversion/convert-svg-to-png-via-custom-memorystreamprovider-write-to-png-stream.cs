// Convert an SVG file to PNG via custom MemoryStreamProvider, write to png_stream.bin.

using System;
using System.IO;
using System.Collections.Generic;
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
    static void Main(string[] args)
    {
        try
        {
            string inputSvgPath = "sample.svg";
            string outputBinPath = "png_stream.bin";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputSvgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""100"" height=""100"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""100"" height=""100"" fill=""red"" />
</svg>";
                File.WriteAllText(inputSvgPath, svgContent);
            }

            // Configure image save options for PNG format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Use custom memory stream provider
            using (var provider = new MemoryStreamProvider())
            {
                // Convert SVG to PNG using the provider
                Aspose.Html.Converters.Converter.ConvertSVG(inputSvgPath, options, provider);

                // Write the first generated PNG stream to a binary file
                if (provider.Streams.Count > 0)
                {
                    var pngStream = provider.Streams[0];
                    pngStream.Position = 0;
                    using (FileStream fileStream = File.Create(outputBinPath))
                    {
                        pngStream.CopyTo(fileStream);
                    }
                }
                else
                {
                    Console.WriteLine("No PNG stream was generated.");
                }
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}