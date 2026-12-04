// Convert EPUB to PNG and pipe the image bytes into a WebSocket stream for real‑time delivery.

using System;
using System.IO;
using System.Collections.Generic;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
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
        if (stream != null)
        {
            stream.Flush();
        }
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
            // Prepare a minimal EPUB file (empty placeholder)
            string epubPath = "sample.epub";
            if (!File.Exists(epubPath))
            {
                File.WriteAllBytes(epubPath, new byte[0]);
            }

            // Open the EPUB file as a stream
            using (Stream epubStream = File.OpenRead(epubPath))
            {
                // Set image save options (default is PNG)
                var options = new Aspose.Html.Saving.ImageSaveOptions();

                // Create the custom stream provider to capture output images
                using (var provider = new MemoryStreamProvider())
                {
                    // Convert EPUB pages to images, storing each page in a memory stream
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                    // Simulate sending each generated image over a WebSocket
                    int pageIndex = 1;
                    foreach (var imageStream in provider.Streams)
                    {
                        imageStream.Position = 0;
                        byte[] imageBytes = imageStream.ToArray();

                        // Simulated WebSocket send (replace with real WebSocket logic as needed)
                        Console.WriteLine($"[WebSocket] Sending page {pageIndex} image, {imageBytes.Length} bytes.");
                        pageIndex++;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}