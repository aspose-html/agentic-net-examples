// Develop a test harness that measures memory usage during in‑memory MHTML to TIFF conversion.

using System;
using System.IO;
using System.Collections.Generic;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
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
        // No action needed for in-memory streams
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
            // Prepare sample HTML content
            string htmlContent = "<html><body><h1>Hello World</h1></body></html>";

            // Create temporary working directory
            string tempDir = Path.Combine(Path.GetTempPath(), "AsposeHtmlExample");
            Directory.CreateDirectory(tempDir);

            // Write HTML to a file
            string htmlPath = Path.Combine(tempDir, "sample.html");
            File.WriteAllText(htmlPath, htmlContent);

            // Convert HTML to MHTML (file based)
            string mhtmlPath = Path.Combine(tempDir, "sample.mhtml");
            var mhtmlOptions = new Aspose.Html.Saving.MHTMLSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, mhtmlOptions, mhtmlPath);

            // Load the MHTML document
            var document = new Aspose.Html.HTMLDocument(mhtmlPath);

            // Measure memory before conversion
            long memoryBefore = GC.GetTotalMemory(true);

            // Set up in‑memory stream provider
            using var provider = new MemoryStreamProvider();

            // Configure image save options for TIFF
            var imageOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            imageOptions.UseAntialiasing = true;
            imageOptions.HorizontalResolution = 300;
            imageOptions.VerticalResolution = 300;

            // Perform MHTML to TIFF conversion in memory
            Aspose.Html.Converters.Converter.ConvertHTML(document, imageOptions, provider);

            // Measure memory after conversion
            long memoryAfter = GC.GetTotalMemory(true);

            Console.WriteLine($"Memory before conversion: {memoryBefore} bytes");
            Console.WriteLine($"Memory after conversion:  {memoryAfter} bytes");

            // Save each generated TIFF stream to a file
            int index = 0;
            foreach (var stream in provider.Streams)
            {
                stream.Position = 0;
                string tiffPath = Path.Combine(tempDir, $"output_{index}.tiff");
                using var fileStream = File.Create(tiffPath);
                stream.CopyTo(fileStream);
                Console.WriteLine($"Saved TIFF page {index} to {tiffPath}");
                index++;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}