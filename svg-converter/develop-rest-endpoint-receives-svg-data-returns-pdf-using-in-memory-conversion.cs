// Develop a REST endpoint that receives SVG data and returns PDF using in‑memory conversion.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class MemoryStreamProvider : ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();
    public IReadOnlyList<MemoryStream> Streams => _streams;
    public Stream GetStream(string name, string extension)
    {
        MemoryStream ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }
    public Stream GetStream(string name, string extension, int page)
    {
        MemoryStream ms = new MemoryStream();
        _streams.Add(ms);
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
        foreach (MemoryStream ms in _streams)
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
            // Sample SVG content
            string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"lightblue\"/></svg>";
            string baseUri = "about:blank";

            // Prepare PDF save options
            PdfSaveOptions options = new PdfSaveOptions();

            // In‑memory stream provider
            using (MemoryStreamProvider provider = new MemoryStreamProvider())
            {
                // Convert SVG to PDF in memory
                Aspose.Html.Converters.Converter.ConvertSVG(svgContent, baseUri, options, provider);

                // Retrieve the generated PDF bytes
                MemoryStream pdfStream = (MemoryStream)provider.Streams[0];
                pdfStream.Position = 0;
                byte[] pdfBytes = pdfStream.ToArray();

                // Simulate HTTP response (here we just write to a file and output info)
                string outputPath = "output.pdf";
                File.WriteAllBytes(outputPath, pdfBytes);
                Console.WriteLine($"PDF generated successfully. Size: {pdfBytes.Length} bytes. Saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}