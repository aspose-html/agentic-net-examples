// Render an MHTML document to PDF using MhtmlRenderer, set PdfRenderingOptions.BackgroundColor to ivory, and store PDF.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html.Rendering.Pdf;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Pdf;
using Aspose.Html.Rendering;

class Program
{
    static void Main()
    {
        try
        {
            string mhtmlPath = "sample.mhtml";
            string pdfPath = "output.pdf";

            // Create a minimal MHTML file if it does not exist
            if (!File.Exists(mhtmlPath))
            {
                string mhtmlContent =
@"Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""

<html><body><h1>Hello MHTML</h1></body></html>
------=_NextPart_000_0000--";
                File.WriteAllText(mhtmlPath, mhtmlContent);
            }

            // Open the MHTML file for reading
            using (FileStream stream = File.OpenRead(mhtmlPath))
            {
                // Configure PDF rendering options with ivory background
                PdfRenderingOptions options = new PdfRenderingOptions();
                options.BackgroundColor = Color.Ivory;

                // Create PDF device
                using (PdfDevice device = new PdfDevice(options, pdfPath))
                {
                    // Render MHTML to PDF
                    MhtmlRenderer renderer = new MhtmlRenderer();
                    renderer.Render(device, stream);
                }
            }

            Console.WriteLine("MHTML has been successfully rendered to PDF: " + pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}