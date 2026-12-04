// Load illustration.html using HTMLDocument, convert to PNG via custom MemoryStreamProvider, then write stream_image.png.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

sealed class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider
{
    public List<MemoryStream> Streams = new List<MemoryStream>();

    public System.IO.Stream GetStream(string name, string extension)
    {
        var ms = new System.IO.MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public System.IO.Stream GetStream(string name, string extension, int page)
    {
        var ms = new System.IO.MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(System.IO.Stream stream)
    {
        // No additional actions required for in-memory streams.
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
            // Prepare input HTML file.
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "illustration.html");
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><h1>Sample Illustration</h1></body></html>");
            }

            // Load HTML document.
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure image save options for PNG.
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Create custom stream provider.
            var provider = new MemoryStreamProvider();

            // Convert HTML to PNG using the provider.
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

            // Retrieve the generated image stream and write to file.
            if (provider.Streams.Count > 0)
            {
                var stream = provider.Streams[0];
                stream.Position = 0;
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "stream_image.png");
                using (var fileStream = File.Create(outputPath))
                {
                    stream.CopyTo(fileStream);
                }
                Console.WriteLine($"Image saved to: {outputPath}");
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