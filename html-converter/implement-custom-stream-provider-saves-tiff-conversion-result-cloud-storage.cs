// Implement a custom ICreateStreamProvider that saves TIFF conversion result to a cloud storage stream.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class MemoryStreamProvider : ICreateStreamProvider, IDisposable
{
    private List<MemoryStream> _streams = new List<MemoryStream>();

    public Stream GetStream(string name, string extension)
    {
        return GetStream(name, extension, 0);
    }

    public Stream GetStream(string name, string extension, int page)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(Stream stream)
    {
        // No action needed; streams are retained for later use.
    }

    public void Dispose()
    {
        foreach (var s in _streams)
        {
            s.Dispose();
        }
    }

    public IReadOnlyList<MemoryStream> Streams => _streams;
}

class Program
{
    static void Main()
    {
        try
        {
            // Path to the source EPUB file (ensure this file exists).
            string epubPath = "sample.epub";

            // Open the EPUB file as a stream.
            using (FileStream epubStream = File.OpenRead(epubPath))
            {
                // Configure image save options for TIFF format.
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);

                // Create the custom stream provider.
                using (MemoryStreamProvider provider = new MemoryStreamProvider())
                {
                    // Convert EPUB to TIFF images, each page written to a separate stream.
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                    // Save each generated TIFF stream to a file (simulating cloud storage).
                    for (int i = 0; i < provider.Streams.Count; i++)
                    {
                        MemoryStream pageStream = provider.Streams[i];
                        pageStream.Position = 0;
                        string outputPath = $"output_page_{i + 1}.tiff";
                        using (FileStream file = File.Create(outputPath))
                        {
                            pageStream.CopyTo(file);
                        }
                        Console.WriteLine($"Saved page {i + 1} to {outputPath}");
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