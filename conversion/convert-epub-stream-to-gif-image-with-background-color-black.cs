// Convert an EPUB stream to a GIF image with ImageSaveOptions.BackgroundColor set to black.

using System;
using System.IO;
using System.Collections.Generic;
using System.Drawing;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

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
        // No action needed for in-memory streams
    }

    public void Dispose()
    {
        foreach (var s in _streams)
        {
            s.Dispose();
        }
    }

    public Stream GetFirstStream()
    {
        return _streams.Count > 0 ? _streams[0] : null;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "output.gif";

            // Open EPUB file stream
            using (FileStream epubStream = File.OpenRead(inputPath))
            {
                // Configure image save options with black background
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
                options.BackgroundColor = Color.Black;

                // Create stream provider to capture the GIF output in memory
                var provider = new MemoryStreamProvider();

                // Convert EPUB to GIF using the provider
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                // Retrieve the generated GIF stream and save to file
                Stream gifStream = provider.GetFirstStream();
                if (gifStream != null)
                {
                    gifStream.Position = 0;
                    using (FileStream file = File.Create(outputPath))
                    {
                        gifStream.CopyTo(file);
                    }
                }

                provider.Dispose();
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}