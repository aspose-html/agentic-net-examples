// Merge three MHTML streams into one PDF, ensuring the FileStream remains open until rendering completes.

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

            if (!File.Exists(inputPath1))
            {
                File.WriteAllText(inputPath1, "<html><body><h1>Document 1</h1></body></html>");
            }
            if (!File.Exists(inputPath2))
            {
                File.WriteAllText(inputPath2, "<html><body><h1>Document 2</h1></body></html>");
            }
            if (!File.Exists(inputPath3))
            {
                File.WriteAllText(inputPath3, "<html><body><h1>Document 3</h1></body></html>");
            }

            using (FileStream fs1 = File.OpenRead(inputPath1))
            using (FileStream fs2 = File.OpenRead(inputPath2))
            using (FileStream fs3 = File.OpenRead(inputPath3))
            using (FileStream outFs = File.Create(outputPath))
            {
                Aspose.Html.HTMLDocument doc1 = new Aspose.Html.HTMLDocument(fs1, "about:blank");
                Aspose.Html.HTMLDocument doc2 = new Aspose.Html.HTMLDocument(fs2, "about:blank");
                Aspose.Html.HTMLDocument doc3 = new Aspose.Html.HTMLDocument(fs3, "about:blank");

                Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(outFs);
                Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
                renderer.Render(pdfDevice, doc1, doc2, doc3);
            }

            Console.WriteLine("Merged PDF created at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}