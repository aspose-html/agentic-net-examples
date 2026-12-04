// While saving supplied local HTML, capture resources in memory, then dispose each MemoryStream after writing to disk to free memory.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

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
        stream.Flush();
    }

    public IReadOnlyList<MemoryStream> Streams => _streams;

    public void Dispose()
    {
        foreach (var s in _streams)
            s.Dispose();
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file path
            string inputHtmlPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            // Ensure the sample HTML file exists
            if (!File.Exists(inputHtmlPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(inputHtmlPath, sampleContent);
            }

            // Define output PDF file path
            string outputPdfPath = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");

            // Load the HTML document from the local file
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath))
            {
                // Prepare PDF save options
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

                // Create the custom stream provider to capture output in memory
                using (MemoryStreamProvider provider = new MemoryStreamProvider())
                {
                    // Convert HTML to PDF, writing result to the provider's memory stream
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

                    // Ensure at least one stream was produced
                    if (provider.Streams.Count > 0)
                    {
                        MemoryStream pdfStream = provider.Streams[0];
                        pdfStream.Position = 0; // Rewind before reading

                        // Write the PDF stream to a file
                        using (FileStream file = File.Create(outputPdfPath))
                        {
                            pdfStream.CopyTo(file);
                        }

                        Console.WriteLine($"PDF saved to: {outputPdfPath}");
                    }
                    else
                    {
                        Console.WriteLine("No output stream was generated.");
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