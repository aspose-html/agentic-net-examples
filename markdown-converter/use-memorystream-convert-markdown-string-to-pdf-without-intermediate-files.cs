// Use MemoryStream to convert a Markdown string to PDF without creating intermediate files on disk.

using System;
using System.IO;
using System.Text;

class CustomStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    public System.Collections.Generic.List<MemoryStream> Streams { get; } = new System.Collections.Generic.List<MemoryStream>();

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
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Sample Markdown content
            string markdown = "# Sample Title\n\nThis is a **markdown** text converted to PDF using Aspose.HTML.";

            // Convert Markdown to HTMLDocument
            using (var markdownStream = new MemoryStream(Encoding.UTF8.GetBytes(markdown)))
            {
                Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");

                // Prepare PDF save options
                var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

                // Create in‑memory stream provider
                using (var provider = new CustomStreamProvider())
                {
                    // Convert HTML to PDF, output goes to the provider
                    Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, pdfOptions, provider);

                    // Retrieve the generated PDF stream
                    MemoryStream pdfStream = provider.Streams[0];
                    pdfStream.Position = 0;

                    // Optionally write the PDF to a file for verification
                    string outputPath = "output.pdf";
                    using (FileStream file = File.Create(outputPath))
                    {
                        pdfStream.CopyTo(file);
                    }

                    Console.WriteLine($"PDF successfully generated and saved to '{outputPath}'.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}