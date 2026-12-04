// Convert a supplied Markdown stream to JPEG by creating an intermediate HTMLDocument with Converter.ConvertMarkdown and rendering through an image stream provider.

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
        // No action needed for in-memory streams
    }

    public void Dispose()
    {
        foreach (var ms in _streams)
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
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);

            string markdownPath = Path.Combine(outputDir, "sample.md");
            string markdownContent = "# Sample Title\n\nThis is a **markdown** document converted to JPEG.";
            File.WriteAllText(markdownPath, markdownContent);

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Prepare image save options for JPEG
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

            // Create in‑memory stream provider
            using (MemoryStreamProvider provider = new MemoryStreamProvider())
            {
                // Render HTML to JPEG into the provider
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

                // Retrieve the generated JPEG stream
                MemoryStream jpegStream = provider.Streams[0];
                jpegStream.Seek(0, SeekOrigin.Begin);

                string outputPath = Path.Combine(outputDir, "output.jpg");
                using (FileStream fs = File.Create(outputPath))
                {
                    jpegStream.CopyTo(fs);
                }
            }

            Console.WriteLine("Markdown has been converted to JPEG successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}