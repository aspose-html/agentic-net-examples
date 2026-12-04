// Load portrait.html using HTMLDocument, convert to JPEG via custom MemoryStreamProvider, and save stream_portrait.jpg.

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
        // No action needed; streams are retained for later use.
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
            // Prepare input HTML file (portrait.html)
            string currentDir = Directory.GetCurrentDirectory();
            string inputPath = Path.Combine(currentDir, "portrait.html");
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Portrait</title></head><body><h1>Portrait Example</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure image save options for JPEG
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

            // Create custom memory stream provider
            using var provider = new MemoryStreamProvider();

            // Convert HTML to JPEG using the provider
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

            // Retrieve the generated JPEG stream
            if (provider.Streams.Count > 0)
            {
                var jpegStream = provider.Streams[0];
                jpegStream.Position = 0;

                // Save the JPEG to a file
                string outputPath = Path.Combine(currentDir, "stream_portrait.jpg");
                using var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
                jpegStream.CopyTo(fileStream);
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