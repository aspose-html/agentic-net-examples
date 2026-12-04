// Convert EPUB to PDF using a custom ICreateStreamProvider that stores the PDF in memory for later processing.

using System;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private System.Collections.Generic.List<System.IO.MemoryStream> _streams = new System.Collections.Generic.List<System.IO.MemoryStream>();

    public System.IO.Stream GetStream(string name, string extension)
    {
        return GetStream(name, extension, 0);
    }

    public System.IO.Stream GetStream(string name, string extension, int page)
    {
        var ms = new System.IO.MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(System.IO.Stream stream)
    {
        // No action needed for in-memory streams that will be read later
    }

    public void Dispose()
    {
        foreach (var s in _streams)
        {
            s.Dispose();
        }
    }

    public System.IO.Stream GetFirstStream()
    {
        return _streams.Count > 0 ? (System.IO.Stream)_streams[0] : null;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string epubPath = "sample.epub";
            string pdfPath = "output.pdf";

            if (!System.IO.File.Exists(epubPath))
            {
                Console.WriteLine($"EPUB file not found at path: {epubPath}");
                return;
            }

            using (System.IO.Stream epubStream = System.IO.File.OpenRead(epubPath))
            {
                var options = new Aspose.Html.Saving.PdfSaveOptions();

                using (var provider = new MemoryStreamProvider())
                {
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                    var pdfStream = provider.GetFirstStream();
                    if (pdfStream != null)
                    {
                        pdfStream.Position = 0;
                        using (System.IO.FileStream file = System.IO.File.Create(pdfPath))
                        {
                            pdfStream.CopyTo(file);
                        }
                        Console.WriteLine($"PDF saved to {pdfPath}. Size: {pdfStream.Length} bytes.");
                    }
                    else
                    {
                        Console.WriteLine("No PDF stream was generated.");
                    }
                }
            }
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}