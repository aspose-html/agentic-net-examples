// Convert EPUB to PNG and log each page conversion status, including success or error messages.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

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
            // Define input EPUB file and output directory
            string inputPath = "sample.epub";
            string outputDir = "output";

            // Ensure the output directory exists
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // Open the EPUB file stream
            using (FileStream epubStream = File.OpenRead(inputPath))
            {
                // Configure image save options (optional resolution settings)
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
                options.HorizontalResolution = 150;
                options.VerticalResolution = 150;

                // Create a custom stream provider to capture each page as a PNG stream
                MemoryStreamProvider provider = new MemoryStreamProvider();

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                // Iterate over the generated streams and save each as a PNG file
                int pageIndex = 1;
                foreach (var stream in provider.Streams)
                {
                    try
                    {
                        stream.Position = 0; // Rewind the stream before reading
                        string outputPath = Path.Combine(outputDir, $"page_{pageIndex}.png");
                        using (FileStream fileStream = File.Create(outputPath))
                        {
                            stream.CopyTo(fileStream);
                        }
                        Console.WriteLine($"Page {pageIndex} converted successfully: {outputPath}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error saving page {pageIndex}: {ex.Message}");
                    }
                    finally
                    {
                        pageIndex++;
                    }
                }

                // Dispose the provider and its streams
                provider.Dispose();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Conversion failed: {ex.Message}");
        }
    }
}