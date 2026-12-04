// Convert an HTMLDocument constructed from a supplied local markup stream and base URI to PNG images using the documented default format using Converter.ConvertHTML with ImageSaveOptions and ICreateStreamProvider.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

sealed class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams = new List<MemoryStream>();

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
        // No special handling required for in-memory streams in this example.
    }

    public void Dispose()
    {
        foreach (var ms in Streams)
        {
            ms.Dispose();
        }
        Streams.Clear();
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML markup
            string htmlContent = "<html><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            byte[] htmlBytes = System.Text.Encoding.UTF8.GetBytes(htmlContent);
            using (var htmlStream = new MemoryStream(htmlBytes))
            {
                // Create HTMLDocument from stream with a base URI
                var document = new Aspose.Html.HTMLDocument(htmlStream, "about:blank");

                // Configure image save options for PNG format
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

                // Create stream provider to capture output in memory
                using (var provider = new MemoryStreamProvider())
                {
                    // Convert HTML to PNG images
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

                    // Access the first generated PNG image
                    if (provider.Streams.Count > 0)
                    {
                        var pngStream = provider.Streams[0];
                        pngStream.Position = 0;

                        // Save the PNG to a file for demonstration purposes
                        string outputPath = "output.png";
                        using (var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                        {
                            pngStream.CopyTo(fileStream);
                        }

                        Console.WriteLine($"PNG image saved to: {Path.GetFullPath(outputPath)}");
                    }
                    else
                    {
                        Console.WriteLine("No PNG images were generated.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}