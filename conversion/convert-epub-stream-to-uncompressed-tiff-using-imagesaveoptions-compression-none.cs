// Convert an EPUB stream to an uncompressed TIFF using ImageSaveOptions.Compression set to None.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private System.Collections.Generic.List<System.IO.MemoryStream> _streams = new System.Collections.Generic.List<System.IO.MemoryStream>();

    public System.IO.Stream GetStream(string name, string extension)
    {
        return GetStream(name, extension, 0);
    }

    public System.IO.Stream GetStream(string name, string extension, int page)
    {
        var ms = new System.IO.MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(System.IO.Stream stream)
    {
        // No action needed for in-memory streams in this example
    }

    public void Dispose()
    {
        foreach (var s in _streams)
        {
            s.Dispose();
        }
    }

    public System.Collections.Generic.IReadOnlyList<System.IO.MemoryStream> Streams => _streams;
}

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path (replace with an existing file path as needed)
            string inputPath = "sample.epub";
            // Ensure the input file exists; create a minimal placeholder if not
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllBytes(inputPath, new byte[0]);
            }

            System.IO.Stream epubStream = System.IO.File.OpenRead(inputPath);

            // Configure image save options for uncompressed TIFF
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            options.Compression = Aspose.Html.Rendering.Image.Compression.None;

            // Create the custom stream provider
            MemoryStreamProvider provider = new MemoryStreamProvider();

            // Perform the conversion
            Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

            // Save each generated page stream to a separate TIFF file
            int pageIndex = 1;
            foreach (var stream in provider.Streams)
            {
                stream.Position = 0;
                string outputPath = $"page_{pageIndex}.tiff";
                using (System.IO.FileStream file = System.IO.File.Create(outputPath))
                {
                    stream.CopyTo(file);
                }
                Console.WriteLine($"Saved page {pageIndex} to {outputPath}");
                pageIndex++;
            }

            // Cleanup
            provider.Dispose();
            epubStream.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}