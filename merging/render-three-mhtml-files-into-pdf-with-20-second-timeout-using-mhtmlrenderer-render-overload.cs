// Render three MHTML files into a PDF while setting a rendering timeout of 20 seconds using MhtmlRenderer.Render overload.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath1 = "sample1.mhtml";
            string inputPath2 = "sample2.mhtml";
            string inputPath3 = "sample3.mhtml";
            string outputPath = "merged.pdf";

            // Create minimal sample MHTML files if they do not exist
            if (!File.Exists(inputPath1))
                File.WriteAllText(inputPath1, "<html><body><h1>Document 1</h1></body></html>");
            if (!File.Exists(inputPath2))
                File.WriteAllText(inputPath2, "<html><body><h1>Document 2</h1></body></html>");
            if (!File.Exists(inputPath3))
                File.WriteAllText(inputPath3, "<html><body><h1>Document 3</h1></body></html>");

            using (FileStream stream1 = File.OpenRead(inputPath1))
            using (FileStream stream2 = File.OpenRead(inputPath2))
            using (FileStream stream3 = File.OpenRead(inputPath3))
            {
                var pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
                var pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPath);
                var mhtmlRenderer = new Aspose.Html.Rendering.MhtmlRenderer();

                // Render three MHTML streams into a single PDF with a 20‑second timeout
                mhtmlRenderer.Render(pdfDevice, TimeSpan.FromSeconds(20), stream1, stream2, stream3);
            }

            Console.WriteLine("PDF created successfully at " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}