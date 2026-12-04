// Render supplied local HTML as PNG pages through Converter.ConvertHTML and a custom ICreateStreamProvider that captures a separate stream for each page.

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
        // No action needed for in-memory streams
    }

    public void Dispose()
    {
        foreach (var ms in Streams)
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
            // Input HTML file path (adjust as needed)
            string inputHtmlPath = "sample.html";

            // Ensure sample HTML exists
            if (!File.Exists(inputHtmlPath))
            {
                File.WriteAllText(inputHtmlPath, "<!DOCTYPE html><html><body><h1>Sample Page</h1><p>This is a test.</p></body></html>");
            }

            // Open HTML file as stream
            using (Stream htmlStream = File.OpenRead(inputHtmlPath))
            {
                // Create HTMLDocument from stream (base URI can be empty)
                var document = new Aspose.Html.HTMLDocument(htmlStream, "about:blank");

                // Configure image save options for PNG
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

                // Create custom stream provider
                using (var provider = new MemoryStreamProvider())
                {
                    // Convert HTML to PNG pages using provider
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

                    // Save each generated page stream to a separate PNG file
                    for (int i = 0; i < provider.Streams.Count; i++)
                    {
                        var pageStream = provider.Streams[i];
                        pageStream.Position = 0;
                        string outputPath = $"output_page_{i + 1}.png";
                        using (FileStream fileStream = File.Create(outputPath))
                        {
                            pageStream.CopyTo(fileStream);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}