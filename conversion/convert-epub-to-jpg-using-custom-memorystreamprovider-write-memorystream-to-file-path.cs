// Convert an EPUB to JPG using a custom MemoryStreamProvider, then write the MemoryStream to a file path.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;
using Aspose.Html.IO;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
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
            string epubPath = "sample.epub";
            string outputDir = "output";

            // Ensure the output directory exists
            Directory.CreateDirectory(outputDir);

            // Create JPEG save options
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Jpeg);

            // Open the EPUB file
            using (Stream epubStream = File.OpenRead(epubPath))
            {
                // Initialize the custom stream provider
                using (MemoryStreamProvider provider = new MemoryStreamProvider())
                {
                    // Convert EPUB to JPEG images (one image per page)
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                    // Save each generated image to a separate JPG file
                    for (int i = 0; i < provider.Streams.Count; i++)
                    {
                        MemoryStream ms = provider.Streams[i];
                        ms.Position = 0;
                        string outputPath = Path.Combine(outputDir, $"page_{i + 1}.jpg");
                        using (FileStream fileStream = File.Create(outputPath))
                        {
                            ms.CopyTo(fileStream);
                        }
                    }
                }
            }

            Console.WriteLine("EPUB conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}