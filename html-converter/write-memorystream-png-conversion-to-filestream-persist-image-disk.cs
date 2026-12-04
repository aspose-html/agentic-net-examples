// Write the MemoryStream obtained from PNG conversion to a FileStream to persist the image on disk.

using System;
using System.IO;
using System.Collections.Generic;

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
            // Sample HTML content
            string html = "<html><body><h1>Hello, Aspose!</h1></body></html>";

            // Create HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Configure PNG image save options
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Use custom stream provider to capture the image in memory
            using var provider = new MemoryStreamProvider();

            // Convert HTML to PNG (output goes to the provider)
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

            // Persist the first generated image stream to a file
            if (provider.Streams.Count > 0)
            {
                var imageStream = provider.Streams[0];
                imageStream.Position = 0;
                using var fileStream = File.Create("output.png");
                imageStream.CopyTo(fileStream);
                Console.WriteLine("Image saved to output.png");
            }
            else
            {
                Console.WriteLine("No image stream was generated.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}