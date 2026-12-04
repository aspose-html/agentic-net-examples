// After converting EPUB to PNG, dispose the source stream after conversion completes to release resources.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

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
        // No action needed for in-memory streams
    }

    public void Dispose()
    {
        foreach (var ms in _streams)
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
            string epubPath = "sample.epub";
            string outputDirectory = "output";

            // Ensure the output directory exists
            Directory.CreateDirectory(outputDirectory);

            // Open the EPUB file as a read-only stream
            using (Stream epubStream = File.OpenRead(epubPath))
            {
                // Set image save options to PNG format
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Png);

                // Create the custom stream provider
                using (MemoryStreamProvider provider = new MemoryStreamProvider())
                {
                    // Perform the conversion
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                    // Iterate through generated page streams and save each as a PNG file
                    int pageIndex = 0;
                    foreach (MemoryStream pageStream in provider.Streams)
                    {
                        pageStream.Position = 0;
                        string outputPath = Path.Combine(outputDirectory, $"page_{pageIndex}.png");
                        using (FileStream fileStream = File.Create(outputPath))
                        {
                            pageStream.CopyTo(fileStream);
                        }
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