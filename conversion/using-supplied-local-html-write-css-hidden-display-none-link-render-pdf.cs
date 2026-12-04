// Using supplied local HTML, write CSS file with .hidden { display: none; }, link it, and render PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string baseDir = Directory.GetCurrentDirectory();
            string htmlPath = Path.Combine(baseDir, "sample.html");
            string cssPath = Path.Combine(baseDir, "style.css");
            string pdfPath = Path.Combine(baseDir, "output.pdf");

            // Create CSS file
            string cssContent = ".hidden { display: none; }";
            File.WriteAllText(cssPath, cssContent);

            // Create HTML file that links the CSS
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8' />
    <title>Sample</title>
    <link rel='stylesheet' href='style.css' />
</head>
<body>
    <div class='hidden'>This text should be hidden in PDF.</div>
    <div>This text is visible.</div>
</body>
</html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Render the document to PDF
            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfPath);
            document.RenderTo(device);

            Console.WriteLine("PDF generated at: " + pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}