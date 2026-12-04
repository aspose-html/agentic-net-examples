// Using supplied local HTML, implement a custom MemoryStreamProvider, pass it to Converter.ConvertEPUB, and retrieve in-memory JPG streams after conversion.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

sealed class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams = new List<MemoryStream>();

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
        // No additional actions required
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
            // Path to the source EPUB file (replace with a real file if available)
            string epubPath = "sample.epub";

            // Ensure the file exists; create an empty placeholder if it does not
            if (!File.Exists(epubPath))
            {
                File.WriteAllBytes(epubPath, new byte[0]);
            }

            // Configure image save options for JPEG format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

            // Create the custom stream provider
            var provider = new MemoryStreamProvider();

            // Open the EPUB file as a stream and perform the conversion
            using (var epubStream = File.OpenRead(epubPath))
            {
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);
            }

            // Access the generated in‑memory JPEG streams
            if (provider.Streams.Count > 0)
            {
                for (int i = 0; i < provider.Streams.Count; i++)
                {
                    var ms = provider.Streams[i];
                    ms.Position = 0;

                    // Example: save each JPEG stream to a file
                    string outputFile = $"page_{i + 1}.jpg";
                    using (var fileStream = new FileStream(outputFile, FileMode.Create, FileAccess.Write))
                    {
                        ms.CopyTo(fileStream);
                    }

                    Console.WriteLine($"Saved image: {outputFile}");
                }
            }
            else
            {
                Console.WriteLine("No JPEG streams were generated.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}