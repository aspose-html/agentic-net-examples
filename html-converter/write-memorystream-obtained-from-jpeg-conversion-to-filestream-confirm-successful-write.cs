// Write the MemoryStream obtained from JPEG conversion to a FileStream and confirm successful write.

using System;
using System.IO;
using System.Collections.Generic;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public Stream GetStream(string name, string extension)
    {
        var memoryStream = new MemoryStream();
        _streams.Add(memoryStream);
        return memoryStream;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        var memoryStream = new MemoryStream();
        _streams.Add(memoryStream);
        return memoryStream;
    }

    public void ReleaseStream(Stream stream)
    {
        // No action needed; streams are retained for later use.
    }

    public void Dispose()
    {
        foreach (var ms in _streams)
        {
            ms.Dispose();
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
            // HTML content to convert
            string htmlContent = "<h1>Convert HTML to JPG File Format!</h1>";

            // Create HTML document (inline content, base URI is current directory)
            var document = new Aspose.Html.HTMLDocument(htmlContent, ".");

            // Set image save options for JPEG format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

            // Create custom stream provider to capture in‑memory output
            var provider = new MemoryStreamProvider();

            // Perform conversion: HTML -> JPEG (in memory)
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

            // Ensure at least one stream was generated
            if (provider.Streams.Count == 0)
                throw new InvalidOperationException("No image streams were generated.");

            // Get the first generated JPEG stream
            var jpegStream = provider.Streams[0];
            jpegStream.Seek(0, SeekOrigin.Begin);

            // Define output file path
            string outputPath = "stream-provider.jpg";

            // Write the memory stream to a file
            using (FileStream fileStream = File.Create(outputPath))
            {
                jpegStream.CopyTo(fileStream);
            }

            Console.WriteLine($"JPEG image successfully written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}