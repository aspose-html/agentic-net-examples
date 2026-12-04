// Merge three MHTML streams into a single PDF while setting PdfRenderingOptions.BackgroundColor to beige.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string mhtmlPath1 = "input1.mhtml";
            string mhtmlPath2 = "input2.mhtml";
            string mhtmlPath3 = "input3.mhtml";
            string outputPdf = "merged.pdf";

            if (!File.Exists(mhtmlPath1))
            {
                File.WriteAllText(mhtmlPath1, "<html><body>Document 1</body></html>");
            }
            if (!File.Exists(mhtmlPath2))
            {
                File.WriteAllText(mhtmlPath2, "<html><body>Document 2</body></html>");
            }
            if (!File.Exists(mhtmlPath3))
            {
                File.WriteAllText(mhtmlPath3, "<html><body>Document 3</body></html>");
            }

            Aspose.Html.Rendering.Pdf.PdfRenderingOptions pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            pdfOptions.BackgroundColor = System.Drawing.Color.Beige;

            Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPdf);

            Aspose.Html.Rendering.MhtmlRenderer mhtmlRenderer = new Aspose.Html.Rendering.MhtmlRenderer();

            using (Stream s1 = File.OpenRead(mhtmlPath1))
            {
                mhtmlRenderer.Render(pdfDevice, s1);
            }
            using (Stream s2 = File.OpenRead(mhtmlPath2))
            {
                mhtmlRenderer.Render(pdfDevice, s2);
            }
            using (Stream s3 = File.OpenRead(mhtmlPath3))
            {
                mhtmlRenderer.Render(pdfDevice, s3);
            }

            Console.WriteLine("Merged PDF created at: " + Path.GetFullPath(outputPdf));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}