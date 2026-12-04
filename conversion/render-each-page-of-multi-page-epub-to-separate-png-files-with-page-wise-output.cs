// Render each page of a multi-page EPUB to separate PNG files by enabling page-wise output in ImageSaveOptions.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

public class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public System.Collections.Generic.IReadOnlyList<MemoryStream> Streams => _streams;

    public System.IO.Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public System.IO.Stream GetStream(string name, string extension, int page)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(System.IO.Stream stream)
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

public class Program
{
    public static void Main()
    {
        try
        {
            // Input EPUB file path (replace with an existing file path)
            string epubPath = "sample.epub";

            // Open the EPUB file as a stream
            using (System.IO.Stream epubStream = System.IO.File.OpenRead(epubPath))
            {
                // Configure image save options for page-wise output
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(800, 600),
                    new Aspose.Html.Drawing.Margin(0)
                );

                // Create the custom stream provider to capture each page as a PNG stream
                MemoryStreamProvider provider = new MemoryStreamProvider();

                // Convert the EPUB to images, each page will be written to a separate stream
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                // Save each generated page stream to a separate PNG file
                for (int i = 0; i < provider.Streams.Count; i++)
                {
                    var pageStream = provider.Streams[i];
                    pageStream.Position = 0; // Rewind before reading

                    string outputPath = $"page_{i + 1}.png";
                    using (System.IO.FileStream fileStream = System.IO.File.Create(outputPath))
                    {
                        pageStream.CopyTo(fileStream);
                    }

                    Console.WriteLine($"Saved page {i + 1} to '{outputPath}'.");
                }

                // Dispose the provider and its streams
                provider.Dispose();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}