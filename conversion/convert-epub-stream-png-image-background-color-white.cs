// Convert an EPUB stream to a PNG image with ImageSaveOptions.BackgroundColor set to white.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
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
        if (stream != null)
        {
            stream.Flush();
        }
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

            // Ensure the input file exists (create a minimal placeholder if needed)
            if (!File.Exists(inputPath))
            {
                // Create an empty EPUB file as a placeholder
                using (var fs = File.Create(inputPath))
                {
                    // No content needed for demonstration purposes
                }
            }

            // Open the EPUB stream
            using (Stream epubStream = File.OpenRead(inputPath))
            {
                // Configure image save options with white background
                ImageSaveOptions options = new ImageSaveOptions();
                options.BackgroundColor = System.Drawing.Color.White;

                // Create the custom stream provider
                using (MemoryStreamProvider provider = new MemoryStreamProvider())
                {
                    // Convert EPUB to images (PNG by default)
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                    // Save each generated page image to a separate PNG file
                    for (int i = 0; i < provider.Streams.Count; i++)
                    {
                        MemoryStream pageStream = provider.Streams[i];
                        pageStream.Position = 0;
                        string outputPath = $"output_page_{i + 1}.png";
                        using (FileStream fileStream = File.Create(outputPath))
                        {
                            pageStream.CopyTo(fileStream);
                        }
                    }
                }
            }

            Console.WriteLine("EPUB conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}