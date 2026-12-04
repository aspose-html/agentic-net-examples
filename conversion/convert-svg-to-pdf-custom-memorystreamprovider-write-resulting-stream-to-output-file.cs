// Convert an SVG file to PDF using custom MemoryStreamProvider and write the resulting stream to a file named output_stream.pdf.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class MemoryStreamProvider : ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();
    public List<MemoryStream> Streams => _streams;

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
        if (stream != null)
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
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.svg";
            if (!File.Exists(inputPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            using (var provider = new MemoryStreamProvider())
            {
                var options = new PdfSaveOptions();
                Aspose.Html.Converters.Converter.ConvertSVG(inputPath, options, provider);

                if (provider.Streams.Count > 0)
                {
                    MemoryStream pdfStream = provider.Streams[0];
                    pdfStream.Position = 0;
                    using (FileStream file = File.OpenWrite("output_stream.pdf"))
                    {
                        pdfStream.CopyTo(file);
                    }
                }
            }

            Console.WriteLine("SVG has been converted to PDF and saved as output_stream.pdf");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}