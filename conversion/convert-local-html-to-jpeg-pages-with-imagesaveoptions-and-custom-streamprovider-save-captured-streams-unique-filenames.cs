// Convert supplied local HTML to JPEG pages through ImageSaveOptions(ImageFormat.Jpeg) and a custom ICreateStreamProvider, then save the captured streams with unique local filenames.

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
        // No special handling needed for in-memory streams
        if (stream != null)
        {
            stream.Flush();
        }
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
            // Prepare input HTML file
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><h1>Sample HTML for JPEG conversion</h1><p>This is a test page.</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Open HTML file as stream
            using (Stream htmlStream = File.OpenRead(inputPath))
            {
                // Create HTMLDocument from stream (base URI can be the directory of the file)
                string baseUri = new Uri(Path.GetDirectoryName(inputPath) + Path.DirectorySeparatorChar).AbsoluteUri;
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlStream, baseUri))
                {
                    // Configure image save options for JPEG
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

                    // Create custom stream provider
                    using (MemoryStreamProvider provider = new MemoryStreamProvider())
                    {
                        // Convert HTML to JPEG pages using the provider
                        Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

                        // Prepare output directory
                        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
                        Directory.CreateDirectory(outputDir);

                        // Save each generated JPEG stream to a separate file
                        for (int i = 0; i < provider.Streams.Count; i++)
                        {
                            MemoryStream ms = provider.Streams[i];
                            ms.Position = 0;
                            string outputPath = Path.Combine(outputDir, $"page_{i + 1}.jpg");
                            using (FileStream fileStream = File.Create(outputPath))
                            {
                                ms.CopyTo(fileStream);
                            }
                        }

                        Console.WriteLine($"Conversion completed. JPEG files are saved to: {outputDir}");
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