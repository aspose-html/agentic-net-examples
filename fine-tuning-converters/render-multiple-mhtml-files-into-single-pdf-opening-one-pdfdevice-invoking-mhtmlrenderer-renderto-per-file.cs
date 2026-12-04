// Render multiple MHTML files into a single PDF by opening one PdfDevice and invoking MhtmlRenderer.RenderTo for each.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input MHTML files (create minimal samples if they do not exist)
            string[] mhtmlFiles = new string[]
            {
                Path.Combine(Directory.GetCurrentDirectory(), "sample1.mhtml"),
                Path.Combine(Directory.GetCurrentDirectory(), "sample2.mhtml")
            };

            foreach (string path in mhtmlFiles)
            {
                if (!File.Exists(path))
                {
                    // Create a minimal MHTML file with simple HTML content
                    string minimalMhtml = "From: <Saved by Aspose.Html>\r\n" +
                                          "Subject: Sample MHTML\r\n" +
                                          "MIME-Version: 1.0\r\n" +
                                          "Content-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n" +
                                          "------=_NextPart_000_0000\r\n" +
                                          "Content-Type: text/html; charset=\"utf-8\"\r\n" +
                                          "Content-Transfer-Encoding: quoted-printable\r\n\r\n" +
                                          "<html><body><h1>Sample MHTML Content</h1></body></html>\r\n" +
                                          "------=_NextPart_000_0000--";
                    File.WriteAllText(path, minimalMhtml);
                }
            }

            // Define output PDF path
            string outputPdf = Path.Combine(Directory.GetCurrentDirectory(), "merged_output.pdf");

            // Create PDF rendering options
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

            // Create a single PDF device for the output file
            Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPdf);

            // Create MHTML renderer
            Aspose.Html.Rendering.MhtmlRenderer mhtmlRenderer = new Aspose.Html.Rendering.MhtmlRenderer();

            // Render each MHTML file into the same PDF device
            foreach (string mhtmlPath in mhtmlFiles)
            {
                using (FileStream mhtmlStream = File.OpenRead(mhtmlPath))
                {
                    mhtmlRenderer.Render(pdfDevice, mhtmlStream);
                }
            }

            // Dispose the device (optional, as using statement would also work)
            pdfDevice.Dispose();

            Console.WriteLine("Successfully merged MHTML files into PDF: " + outputPdf);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}