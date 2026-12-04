// Use ICreateStreamProvider to write converted JPEG data directly to a cloud storage stream.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.IO;

class MemoryStreamProvider : ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public IReadOnlyList<MemoryStream> Streams => _streams;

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
        // No disposal here; streams are kept for later reading.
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
            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello World</h1></body></html>";

            // Create HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Set JPEG image save options
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

            // Create the custom stream provider
            using (var provider = new MemoryStreamProvider())
            {
                // Convert HTML to JPEG using the provider
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

                // Retrieve the first generated JPEG stream
                if (provider.Streams.Count > 0)
                {
                    var jpegStream = provider.Streams[0];
                    jpegStream.Seek(0, SeekOrigin.Begin);

                    // Simulate writing to a cloud storage stream (here using a file)
                    string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.jpg");
                    using (var fileStream = File.Create(outputPath))
                    {
                        jpegStream.CopyTo(fileStream);
                    }

                    Console.WriteLine($"JPEG image saved to: {outputPath}");
                }
                else
                {
                    Console.WriteLine("No JPEG streams were generated.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}