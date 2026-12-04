// Convert EPUB to PDF and direct the result to a user-implemented ICreateStreamProvider for custom storage.

using System;
using System.IO;
using System.Collections.Generic;

public class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public Stream GetStream(string name, string extension)
    {
        return GetStream(name, extension, 0);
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
    }

    public void Dispose()
    {
        foreach (var ms in _streams)
        {
            ms.Dispose();
        }
    }

    public MemoryStream GetFirstStream()
    {
        return _streams.Count > 0 ? _streams[0] : null;
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            string epubPath = "sample.epub";
            string outputPdfPath = "output.pdf";

            // Ensure the input file exists (placeholder for example purposes)
            if (!File.Exists(epubPath))
            {
                File.WriteAllBytes(epubPath, new byte[0]);
            }

            using (Stream epubStream = File.OpenRead(epubPath))
            {
                var options = new Aspose.Html.Saving.PdfSaveOptions();
                var provider = new MemoryStreamProvider();

                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                MemoryStream resultStream = provider.GetFirstStream();
                if (resultStream != null)
                {
                    resultStream.Position = 0;
                    using (FileStream fileStream = File.Create(outputPdfPath))
                    {
                        resultStream.CopyTo(fileStream);
                    }
                    Console.WriteLine($"EPUB successfully converted to PDF: {outputPdfPath}");
                }
                else
                {
                    Console.WriteLine("Conversion completed, but no PDF stream was generated.");
                }

                provider.Dispose();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}