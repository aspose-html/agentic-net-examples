// Using supplied local HTML, apply Converter.ConvertEPUB on a FileStream together with ImageSaveOptions to generate a multi-page PNG sequence.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

sealed class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, System.IDisposable
{
    public System.Collections.Generic.List<System.IO.MemoryStream> Streams { get; } = new System.Collections.Generic.List<System.IO.MemoryStream>();

    public System.IO.Stream GetStream(string name, string extension)
    {
        var ms = new System.IO.MemoryStream();
        this.Streams.Add(ms);
        return ms;
    }

    public System.IO.Stream GetStream(string name, string extension, int page)
    {
        var ms = new System.IO.MemoryStream();
        this.Streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(System.IO.Stream stream)
    {
        // No action needed for in-memory streams
    }

    public void Dispose()
    {
        foreach (var ms in this.Streams)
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
            // Define input EPUB file and output directory
            string inputPath = "sample.epub";
            string outputDir = "output_images";

            // Ensure the output directory exists
            if (!System.IO.Directory.Exists(outputDir))
            {
                System.IO.Directory.CreateDirectory(outputDir);
            }

            // Open the EPUB file as a stream
            using (System.IO.Stream epubStream = System.IO.File.OpenRead(inputPath))
            {
                // Configure image save options for PNG format
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

                // Create the custom stream provider
                using (MemoryStreamProvider provider = new MemoryStreamProvider())
                {
                    // Convert EPUB to a sequence of PNG images (one per page)
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                    // Save each generated page image to a separate PNG file
                    for (int i = 0; i < provider.Streams.Count; i++)
                    {
                        var pageStream = provider.Streams[i];
                        pageStream.Position = 0;

                        string outputPath = System.IO.Path.Combine(outputDir, $"page_{i + 1}.png");
                        using (System.IO.Stream fileStream = System.IO.File.Create(outputPath))
                        {
                            pageStream.CopyTo(fileStream);
                        }
                    }
                }
            }

            Console.WriteLine("EPUB conversion to PNG sequence completed successfully.");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}