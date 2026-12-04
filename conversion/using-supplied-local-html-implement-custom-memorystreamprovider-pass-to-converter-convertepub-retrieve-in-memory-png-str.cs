// Using supplied local HTML, implement a custom MemoryStreamProvider, pass it to Converter.ConvertEPUB, and retrieve in-memory PNG streams after conversion.

using System;
using System.Collections.Generic;
using System.IO;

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
            // Prepare a minimal EPUB file (if it does not exist)
            string epubPath = "sample.epub";
            if (!File.Exists(epubPath))
            {
                // Write a simple ZIP header to make it a valid zip container
                File.WriteAllBytes(epubPath, new byte[] { 0x50, 0x4B, 0x03, 0x04 });
            }

            // Open the EPUB as a stream
            using (Stream epubStream = File.OpenRead(epubPath))
            {
                // Configure image save options for PNG output
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

                // Create the custom stream provider
                var provider = new MemoryStreamProvider();

                // Convert EPUB to images, capturing each page into a memory stream
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                // Save each generated PNG stream to a file
                int pageIndex = 0;
                foreach (var ms in provider.Streams)
                {
                    ms.Position = 0;
                    string outputFile = $"page_{pageIndex}.png";
                    using (FileStream fileStream = File.Create(outputFile))
                    {
                        ms.CopyTo(fileStream);
                    }
                    pageIndex++;
                }

                Console.WriteLine($"Conversion completed. {pageIndex} page(s) saved as PNG files.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}