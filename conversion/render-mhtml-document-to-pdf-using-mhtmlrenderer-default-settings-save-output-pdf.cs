// Render an MHTML document to PDF using MhtmlRenderer with default settings and save the output PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.pdf";

            // Create a minimal MHTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalMhtml = @"From: test@example.com
Subject: Sample MHTML

<html><body><p>Hello, MHTML!</p></body></html>";
                File.WriteAllText(inputPath, minimalMhtml);
            }

            using (FileStream stream = File.OpenRead(inputPath))
            {
                var renderer = new Aspose.Html.Rendering.MhtmlRenderer();
                var pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
                var device = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPath);
                renderer.Render(device, stream);
            }

            Console.WriteLine("MHTML document has been rendered to PDF successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}