// Convert an EPUB to BMP images while keeping the input stream open until conversion completes.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public System.Collections.Generic.IReadOnlyList<MemoryStream> Streams => _streams;

    public System.IO.Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public System.IO.Stream GetStream(string name, string extension, int page)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(System.IO.Stream stream)
    {
        // No action needed; streams are kept for later reading.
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
            // Input EPUB file path (replace with an existing file or create a minimal one)
            string inputPath = "sample.epub";
            // Ensure the sample file exists (create an empty file for demonstration)
            if (!File.Exists(inputPath))
            {
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            // Output path for the first page BMP (simulating external network stream)
            string outputPath = "first_page.bmp";

            using (System.IO.Stream epubStream = System.IO.File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                var provider = new MemoryStreamProvider();

                // Convert EPUB to BMP images, streams are stored in the provider
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                // Ensure at least one page was generated
                if (provider.Streams.Count > 0)
                {
                    var firstStream = provider.Streams[0];
                    firstStream.Position = 0; // rewind

                    using (System.IO.Stream outputStream = System.IO.File.Create(outputPath))
                    {
                        firstStream.CopyTo(outputStream);
                    }

                    Console.WriteLine($"First page BMP saved to '{outputPath}'.");
                }
                else
                {
                    Console.WriteLine("No pages were generated from the EPUB.");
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