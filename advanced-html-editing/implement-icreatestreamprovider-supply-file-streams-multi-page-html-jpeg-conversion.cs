// Implement ICreateStreamProvider to supply file streams for multi‑page HTML to JPEG conversion.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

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
            // Prepare sample HTML file
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><h1>Sample Page</h1></body></html>");
            }

            // Configure image save options for JPEG
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

            // Create the custom stream provider
            var provider = new MemoryStreamProvider();

            // Convert HTML to JPEG pages using the provider
            Aspose.Html.Converters.Converter.ConvertHTML(inputPath, options, provider);

            // Save each generated page stream to a separate JPEG file
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            for (int i = 0; i < provider.Streams.Count; i++)
            {
                var ms = provider.Streams[i];
                ms.Position = 0;
                string outputPath = Path.Combine(outputDir, $"page_{i + 1}.jpg");
                using (FileStream fileStream = File.Create(outputPath))
                {
                    ms.CopyTo(fileStream);
                }
            }

            Console.WriteLine("Conversion completed. JPEG files are saved in: " + outputDir);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}