// Convert an HTMLDocument constructed from a supplied local markup stream and base URI to DOCX using Converter.ConvertHTML with DocSaveOptions and ICreateStreamProvider.

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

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
        stream.Flush();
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
            string inputPath = "sample.html";
            string outputPath = "output.docx";
            string baseUri = "about:blank";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><h1>Hello World</h1></body></html>");
            }

            using (FileStream htmlStream = File.OpenRead(inputPath))
            {
                // Load HTMLDocument from stream with base URI
                var document = new Aspose.Html.HTMLDocument(htmlStream, baseUri);

                // Prepare DOCX save options
                var saveOptions = new Aspose.Html.Saving.DocSaveOptions();

                // Create in‑memory stream provider
                using (var provider = new MemoryStreamProvider())
                {
                    // Convert HTML to DOCX using the provider
                    Aspose.Html.Converters.Converter.ConvertHTML(document, saveOptions, provider);

                    // Retrieve the generated DOCX stream
                    var memory = provider.Streams.First();
                    memory.Seek(0, SeekOrigin.Begin);

                    // Write the DOCX to a file
                    using (FileStream fs = File.Create(outputPath))
                    {
                        memory.CopyTo(fs);
                    }
                }
            }

            Console.WriteLine("Conversion completed successfully. Output saved to: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}