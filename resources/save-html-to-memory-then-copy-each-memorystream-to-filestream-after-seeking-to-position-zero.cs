// Save HTML to memory, then copy each MemoryStream to a FileStream after seeking to position zero.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams { get; } = new List<MemoryStream>();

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
        // No disposal here; streams are needed after conversion.
    }

    public void Dispose()
    {
        foreach (var s in Streams)
        {
            s.Dispose();
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare HTML content
            string html = "<html><body><h1>Hello, World!</h1></body></html>";
            string baseUri = "about:blank";

            // Create HTML document from inline content
            HTMLDocument document = new HTMLDocument(html, baseUri);

            // Configure PDF save options
            PdfSaveOptions options = new PdfSaveOptions();

            // Initialize custom stream provider
            using (MemoryStreamProvider provider = new MemoryStreamProvider())
            {
                // Convert HTML to PDF, output captured in memory streams
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

                // Prepare output directory
                string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
                Directory.CreateDirectory(outputDir);

                // Copy each memory stream to a file
                for (int i = 0; i < provider.Streams.Count; i++)
                {
                    MemoryStream resultStream = provider.Streams[i];
                    resultStream.Position = 0;

                    string outputPath = Path.Combine(outputDir, $"result_{i + 1}.pdf");
                    using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        resultStream.CopyTo(fileStream);
                    }
                }
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}