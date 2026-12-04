// Use custom MemoryStreamProvider as ICreateStreamProvider to generate PDF from MHTML without writing intermediate files.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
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
        if (stream != null)
        {
            stream.Flush();
        }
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
    static void Main()
    {
        try
        {
            // Sample MHTML content (minimal multipart format)
            string mhtml = @"From: <Saved by Example>
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""

<html><body><h1>Hello from MHTML</h1></body></html>
------=_NextPart_000_0000--";

            byte[] mhtmlBytes = Encoding.UTF8.GetBytes(mhtml);
            using (MemoryStream mhtmlStream = new MemoryStream(mhtmlBytes))
            {
                // Ensure the stream is positioned at the beginning
                mhtmlStream.Position = 0;

                // PDF save options
                Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

                // Custom in‑memory stream provider
                using (MemoryStreamProvider provider = new MemoryStreamProvider())
                {
                    // Convert MHTML to PDF using the provider
                    Aspose.Html.Converters.Converter.ConvertMHTML(mhtmlStream, pdfOptions, provider);

                    // Retrieve the generated PDF stream
                    MemoryStream pdfStream = provider.Streams[0];
                    pdfStream.Position = 0;
                    byte[] pdfBytes = pdfStream.ToArray();

                    // Write the PDF to a file for verification
                    string outputPath = "output.pdf";
                    File.WriteAllBytes(outputPath, pdfBytes);
                    Console.WriteLine($"PDF generated successfully. Size: {pdfBytes.Length} bytes. Saved to '{outputPath}'.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}