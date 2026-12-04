// Create a unit test that verifies the generated TIFF file contains the expected number of pages.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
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
        // No action needed; streams are kept for later inspection.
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
            // Prepare a minimal HTML file with two pages.
            string htmlPath = "sample.html";
            string htmlContent = @"
<!DOCTYPE html>
<html>
<head>
    <style>
        @page { size: A4; margin: 20mm; }
        .page { page-break-after: always; height: 1000px; }
    </style>
</head>
<body>
    <div class='page'><h1>Page 1</h1></div>
    <div class='page'><h1>Page 2</h1></div>
</body>
</html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Set up image save options for TIFF.
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            // Optional: configure resolution.
            options.HorizontalResolution = 150;
            options.VerticalResolution = 150;

            // Create the custom stream provider.
            using (MemoryStreamProvider provider = new MemoryStreamProvider())
            {
                // Convert HTML to multi‑page TIFF using the provider.
                Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, provider);

                // Verify the expected number of pages.
                int expectedPageCount = 2;
                int actualPageCount = provider.Streams.Count;

                if (actualPageCount != expectedPageCount)
                {
                    throw new Exception($"TIFF page count verification failed. Expected {expectedPageCount}, but got {actualPageCount}.");
                }

                Console.WriteLine("TIFF page count verification passed.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}