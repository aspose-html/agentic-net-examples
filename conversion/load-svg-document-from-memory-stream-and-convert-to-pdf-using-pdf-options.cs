// Load an SVG document from a memory stream and convert it to PDF using PdfSaveOptions.

using System;
using System.IO;
using System.Collections.Generic;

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
            // Sample SVG content
            string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>";
            string baseUri = "about:blank";
            string outputPath = "output.pdf";

            // Load SVG from a memory stream
            using (MemoryStream svgStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(svgContent)))
            {
                Aspose.Html.Dom.Svg.SVGDocument svgDocument = new Aspose.Html.Dom.Svg.SVGDocument(svgStream, baseUri);

                // Prepare PDF save options
                Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

                // Convert SVG to PDF using a custom stream provider
                using (MemoryStreamProvider provider = new MemoryStreamProvider())
                {
                    Aspose.Html.Converters.Converter.ConvertSVG(svgDocument, pdfOptions, provider);

                    // Retrieve the generated PDF stream and write it to a file
                    if (provider.Streams.Count > 0)
                    {
                        MemoryStream pdfStream = provider.Streams[0];
                        pdfStream.Position = 0;
                        using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                        {
                            pdfStream.CopyTo(fileStream);
                        }
                        Console.WriteLine("SVG successfully converted to PDF: " + outputPath);
                    }
                    else
                    {
                        Console.WriteLine("No PDF data was generated.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}