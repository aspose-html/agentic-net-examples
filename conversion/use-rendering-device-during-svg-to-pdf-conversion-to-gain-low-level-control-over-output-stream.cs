// Use a rendering device during SVG to PDF conversion to gain low-level control over the output stream.

using System;
using System.IO;
using System.Collections.Generic;

class MyStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public System.IO.Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public System.IO.Stream GetStream(string name, string extension, int page)
    {
        return GetStream(name, extension);
    }

    public void ReleaseStream(System.IO.Stream stream)
    {
        stream.Flush();
    }

    public void Dispose()
    {
        foreach (var s in _streams)
        {
            s.Dispose();
        }
    }

    public IReadOnlyList<MemoryStream> Streams => _streams;
}

class Program
{
    static void Main()
    {
        try
        {
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>";
            string baseUri = "about:blank";

            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

            var document = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, baseUri);
            var renderer = new Aspose.Html.Rendering.SvgRenderer();

            using (var provider = new MyStreamProvider())
            {
                var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, provider);
                renderer.Render(device, document);

                if (provider.Streams.Count > 0)
                {
                    var pdfStream = provider.Streams[0];
                    pdfStream.Position = 0;
                    using (var fileStream = new FileStream("output.pdf", FileMode.Create, FileAccess.Write))
                    {
                        pdfStream.CopyTo(fileStream);
                    }
                    Console.WriteLine("PDF saved to output.pdf");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}