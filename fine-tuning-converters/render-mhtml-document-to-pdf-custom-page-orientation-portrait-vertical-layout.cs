// Render an MHTML document to PDF with a custom page orientation set to Portrait for vertical layout.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string sourcePath = "sample.mhtml";
            string resultPath = "output.pdf";

            // Create a minimal MHTML file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string mhtmlContent = 
@"From: <Saved by Aspose>
Subject: Sample MHTML
Date: Thu, 1 Jan 1970 00:00:00 +0000
MIME-Version: 1.0
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""
Content-Transfer-Encoding: quoted-printable

<html><body><h1>Hello MHTML</h1></body></html>
------=_NextPart_000_0000--";
                File.WriteAllText(sourcePath, mhtmlContent);
            }

            // Configure PDF save options with portrait page size (A4)
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            // A4 portrait size in points: 595 x 842
            pdfOptions.PageSetup.AnyPage = new Page(new Size(595, 842));

            // Open the MHTML file as a stream
            using (FileStream stream = File.OpenRead(sourcePath))
            {
                // Convert MHTML to PDF
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, pdfOptions, resultPath);
            }

            Console.WriteLine("MHTML has been successfully converted to PDF: " + resultPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}