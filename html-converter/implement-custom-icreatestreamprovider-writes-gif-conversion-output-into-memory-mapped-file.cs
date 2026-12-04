// Implement a custom ICreateStreamProvider that writes GIF conversion output into a memory‑mapped file.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public System.IO.Stream GetStream(string name, string extension)
    {
        return GetStream(name, extension, 0);
    }

    public System.IO.Stream GetStream(string name, string extension, int page)
    {
        var stream = new MemoryStream();
        _streams.Add(stream);
        return stream;
    }

    public void ReleaseStream(System.IO.Stream stream)
    {
        // No action needed; streams are retained for later use.
    }

    public void Dispose()
    {
        foreach (var s in _streams)
        {
            s.Dispose();
        }
        _streams.Clear();
    }

    public IReadOnlyList<MemoryStream> Streams => _streams;
}

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file (replace with a valid path if available)
            string epubPath = "sample.epub";
            // Output GIF file path
            string outputGifPath = "output.gif";

            // Ensure the provider is disposed after use
            using (var provider = new MemoryStreamProvider())
            {
                // Open the EPUB file stream
                using (FileStream epubStream = File.OpenRead(epubPath))
                {
                    // Configure image save options for GIF format
                    var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);

                    // Perform the conversion, output will be written to the provider's streams
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);
                }

                // Retrieve the first generated GIF stream
                System.IO.Stream gifStream = provider.Streams.Count > 0 ? provider.Streams[0] : null;

                if (gifStream != null)
                {
                    gifStream.Position = 0;
                    using (FileStream outFile = File.Create(outputGifPath))
                    {
                        gifStream.CopyTo(outFile);
                    }
                    Console.WriteLine($"GIF image saved to: {outputGifPath}");
                }
                else
                {
                    Console.WriteLine("No GIF stream was generated.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}