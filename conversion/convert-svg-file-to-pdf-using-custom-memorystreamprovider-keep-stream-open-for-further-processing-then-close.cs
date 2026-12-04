// Convert an SVG file to PDF using custom MemoryStreamProvider while keeping the stream open for further processing, then close.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class MemoryStreamProvider : ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams { get; } = new List<MemoryStream>();

    public Stream GetStream(string name, string extension)
    {
        MemoryStream ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        return GetStream(name, extension);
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
        for (int i = Streams.Count - 1; i >= 0; i--)
        {
            Streams[i].Dispose();
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string svgContent = "<svg width=\"200\" height=\"200\" xmlns=\"http://www.w3.org/2000/svg\"><rect width=\"200\" height=\"200\" fill=\"lightblue\"/></svg>";
            string baseUri = "about:blank";
            PdfSaveOptions options = new PdfSaveOptions();

            using (MemoryStreamProvider provider = new MemoryStreamProvider())
            {
                Aspose.Html.Converters.Converter.ConvertSVG(svgContent, baseUri, options, provider);

                if (provider.Streams.Count > 0)
                {
                    MemoryStream pdfStream = provider.Streams[0];
                    pdfStream.Position = 0;

                    // Example further processing: save to a file
                    string outputPath = "output.pdf";
                    using (FileStream file = File.OpenWrite(outputPath))
                    {
                        pdfStream.CopyTo(file);
                    }

                    Console.WriteLine("SVG has been converted to PDF and saved to: " + outputPath);
                }
                else
                {
                    Console.WriteLine("No PDF stream was generated.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}