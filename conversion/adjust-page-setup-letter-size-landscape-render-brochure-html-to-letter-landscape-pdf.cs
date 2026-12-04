// Adjust PageSetup to Letter size landscape, render brochure.html to LetterLandscape.pdf using PdfRenderingOptions.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "brochure.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><h1>Sample Brochure</h1></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

            // Letter size (8.5in x 11in) landscape: width = 11in, height = 8.5in (points = inches * 72)
            var anyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(792, 612));
            options.PageSetup.AnyPage = anyPage;

            string outputPath = "LetterLandscape.pdf";
            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            document.RenderTo(device);

            Console.WriteLine("PDF generated at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}