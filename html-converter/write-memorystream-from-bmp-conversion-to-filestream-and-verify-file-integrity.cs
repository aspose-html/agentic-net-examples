// Write the MemoryStream obtained from BMP conversion to a FileStream and verify file integrity.

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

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
        // No action needed; streams are kept for later reading.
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
            // Create a minimal HTML file as input.
            string htmlPath = "sample.html";
            using (var writer = new StreamWriter(htmlPath))
            {
                writer.Write("<html><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            }

            // Prepare the custom stream provider.
            var provider = new MemoryStreamProvider();

            // Set image save options to BMP format.
            var options = new ImageSaveOptions(ImageFormat.Bmp);

            // Convert HTML to BMP images using the provider.
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, provider);

            // Ensure at least one image was generated.
            if (provider.Streams.Count == 0)
            {
                Console.WriteLine("No image streams were generated.");
                return;
            }

            // Write the first generated BMP stream to a file.
            var firstStream = provider.Streams[0];
            firstStream.Position = 0;
            string outputPath = "output.bmp";
            using (var fileStream = File.OpenWrite(outputPath))
            {
                firstStream.CopyTo(fileStream);
            }

            // Verify file integrity by comparing byte arrays.
            firstStream.Position = 0;
            byte[] originalBytes = firstStream.ToArray();
            byte[] fileBytes = File.ReadAllBytes(outputPath);
            bool isIdentical = Enumerable.SequenceEqual(originalBytes, fileBytes);
            Console.WriteLine("File integrity check: " + (isIdentical ? "Passed" : "Failed"));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}