// Write the MemoryStream obtained from TIFF conversion to a FileStream and log the file size.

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
        // No action needed; streams are kept for later use.
        if (stream != null && stream.CanSeek)
        {
            stream.Flush();
        }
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
    static void Main(string[] args)
    {
        try
        {
            // Prepare a minimal HTML file as source.
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<html><body><h1>Hello TIFF</h1></body></html>");
            }

            // Set up image save options for TIFF format.
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);

            // Create the custom stream provider to capture in‑memory TIFF pages.
            using (MemoryStreamProvider provider = new MemoryStreamProvider())
            {
                // Convert HTML to TIFF using the provider.
                Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, provider);

                // Write each captured MemoryStream to a file and log its size.
                int index = 0;
                foreach (var ms in provider.Streams)
                {
                    ms.Position = 0;
                    string outputPath = $"output_{index}.tiff";
                    using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        ms.CopyTo(fs);
                    }

                    FileInfo info = new FileInfo(outputPath);
                    Console.WriteLine($"Saved TIFF page {index} to '{outputPath}' – size: {info.Length} bytes");
                    index++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}