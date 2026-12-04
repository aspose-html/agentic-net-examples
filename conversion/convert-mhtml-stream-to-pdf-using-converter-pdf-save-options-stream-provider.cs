// Convert an MHTML stream to PDF using Converter.ConvertMHTML with PdfSaveOptions and ICreateStreamProvider.

using System;
using System.IO;
using System.Collections.Generic;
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
        MemoryStream ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(Stream stream)
    {
        // No action needed
    }

    public void Dispose()
    {
        foreach (MemoryStream s in Streams)
        {
            s.Dispose();
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.mht";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                // Create a minimal MHTML file (simple HTML content)
                File.WriteAllText(inputPath, "<html><body><h1>Sample MHTML</h1></body></html>");
            }

            using (FileStream stream = File.OpenRead(inputPath))
            {
                PdfSaveOptions options = new PdfSaveOptions();
                using (MemoryStreamProvider provider = new MemoryStreamProvider())
                {
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, provider);

                    if (provider.Streams.Count > 0)
                    {
                        MemoryStream pdfStream = provider.Streams[0];
                        pdfStream.Position = 0;
                        using (FileStream outFile = File.Create(outputPath))
                        {
                            pdfStream.CopyTo(outFile);
                        }
                        Console.WriteLine("PDF saved to: " + outputPath);
                    }
                    else
                    {
                        Console.WriteLine("No PDF stream was generated.");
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