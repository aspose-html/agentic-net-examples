// Convert an EPUB stream to a BMP image with ImageSaveOptions.BackgroundColor set to black.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

class MemoryStreamProvider : ICreateStreamProvider, IDisposable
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
        // No action needed; streams are kept for later use.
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
            // Input EPUB file path
            string inputPath = "sample.epub";
            // Output BMP file path
            string outputPath = "output.bmp";

            // Ensure the input file exists (for demonstration purposes, create an empty file if missing)
            if (!File.Exists(inputPath))
            {
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            using (Stream epubStream = File.OpenRead(inputPath))
            {
                // Configure image save options for BMP with black background
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                options.BackgroundColor = System.Drawing.Color.Black;

                // Create custom stream provider to capture in‑memory output
                var provider = new MemoryStreamProvider();

                // Convert EPUB to BMP image(s) stored in the provider
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                // Retrieve the first generated image stream
                if (provider.Streams.Count > 0)
                {
                    using (Stream firstImage = provider.Streams[0])
                    {
                        firstImage.Position = 0;
                        using (Stream outputFile = File.Create(outputPath))
                        {
                            firstImage.CopyTo(outputFile);
                        }
                    }

                    Console.WriteLine($"Conversion succeeded. Image saved to '{outputPath}'.");
                }
                else
                {
                    Console.WriteLine("No image streams were generated.");
                }

                provider.Dispose();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}