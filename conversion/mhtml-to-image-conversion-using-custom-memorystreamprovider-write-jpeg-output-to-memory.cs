// Perform MHTML-to-image conversion using a custom MemoryStreamProvider to write JPEG output to memory.

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider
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
        // No action needed for in-memory streams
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
            // Prepare sample MHTML file
            string inputPath = "sample.mht";
            if (!File.Exists(inputPath))
            {
                string mhtmlContent = @"From: <Saved by Example>
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""

<html><body><h1>Hello MHTML</h1></body></html>
------=_NextPart_000_0000--";
                File.WriteAllText(inputPath, mhtmlContent);
            }

            // Open input MHTML stream
            using (Stream inputStream = File.OpenRead(inputPath))
            {
                // Set image save options for JPEG
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

                // Create custom memory stream provider
                var provider = new MemoryStreamProvider();

                // Convert MHTML to JPEG images (in-memory)
                Aspose.Html.Converters.Converter.ConvertMHTML(inputStream, options, provider);

                // Retrieve the first generated image stream
                if (provider.Streams.Count > 0)
                {
                    var memory = provider.Streams.First();
                    memory.Seek(0, SeekOrigin.Begin);

                    // Save the image to a file
                    string outputPath = "output.jpg";
                    using (FileStream fs = File.Create(outputPath))
                    {
                        memory.CopyTo(fs);
                    }

                    Console.WriteLine($"MHTML converted to JPEG successfully. Image saved to '{outputPath}'.");
                }
                else
                {
                    Console.WriteLine("No image streams were generated.");
                }

                // Dispose provider and its streams
                provider.Dispose();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}