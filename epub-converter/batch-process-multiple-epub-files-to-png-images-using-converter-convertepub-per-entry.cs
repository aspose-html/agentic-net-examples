// Batch process multiple EPUB files to PNG images by programmatically invoking Converter.ConvertEPUB for each entry.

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
            // Define input EPUB files (replace with actual paths as needed)
            string[] epubFiles = new string[]
            {
                "sample1.epub",
                "sample2.epub"
            };

            // Output base directory
            string outputBaseDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputBaseDir);

            foreach (var epubPath in epubFiles)
            {
                if (!File.Exists(epubPath))
                {
                    Console.WriteLine($"Input file not found: {epubPath}");
                    continue;
                }

                using (FileStream epubStream = File.OpenRead(epubPath))
                using (var provider = new MemoryStreamProvider())
                {
                    // Set up image save options (default PNG)
                    var options = new Aspose.Html.Saving.ImageSaveOptions();

                    // Convert EPUB to images (one image per page)
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                    // Prepare subfolder for this EPUB
                    string epubName = Path.GetFileNameWithoutExtension(epubPath);
                    string epubOutputDir = Path.Combine(outputBaseDir, epubName);
                    Directory.CreateDirectory(epubOutputDir);

                    // Save each generated image stream to a PNG file
                    for (int i = 0; i < provider.Streams.Count; i++)
                    {
                        var ms = provider.Streams[i];
                        ms.Position = 0; // rewind

                        string outputPath = Path.Combine(epubOutputDir, $"page_{i + 1}.png");
                        using (FileStream fileStream = File.Create(outputPath))
                        {
                            ms.CopyTo(fileStream);
                        }

                        Console.WriteLine($"Saved page {i + 1} of '{epubName}' to: {outputPath}");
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