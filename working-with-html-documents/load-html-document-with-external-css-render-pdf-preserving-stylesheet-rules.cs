// Load an HTML document with external CSS and render it to PDF preserving stylesheet rules.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);

            // Create sample CSS file
            string cssPath = Path.Combine(outputDir, "style.css");
            string cssContent = "body { font-family: Arial, sans-serif; background-color: #f0f0f0; } h1 { color: #2e6da4; }";
            File.WriteAllText(cssPath, cssContent);

            // Create sample HTML file that references the external CSS
            string htmlPath = Path.Combine(outputDir, "sample.html");
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"" />
    <title>Sample Document</title>
    <link rel=""stylesheet"" type=""text/css"" href=""style.css"" />
</head>
<body>
    <h1>Hello, Aspose.HTML!</h1>
    <p>This PDF is generated from HTML with external CSS.</p>
</body>
</html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document (external CSS will be applied)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Render to PDF preserving stylesheet rules
            string pdfPath = Path.Combine(outputDir, "output.pdf");
            using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfPath))
            {
                document.RenderTo(device);
            }

            Console.WriteLine("PDF generated successfully at: " + pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}