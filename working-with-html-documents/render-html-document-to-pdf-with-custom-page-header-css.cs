// Render an HTML document to PDF while embedding a custom page header defined in CSS.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define output PDF path
            string outputPath = "output.pdf";

            // Inline HTML content with a header element
            string htmlContent = "<!DOCTYPE html><html><head></head><body><header>My Custom Header</header><div>Sample content for PDF rendering. This text will appear below the header on each page.</div></body></html>";

            // Create HTML document from inline content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create style element to define fixed header via CSS
            Aspose.Html.Dom.Element styleElement = document.CreateElement("style");
            Aspose.Html.HTMLElement style = (Aspose.Html.HTMLElement)styleElement;
            style.InnerHTML = @"
header {
    position: fixed;
    top: 0;
    left: 0;
    right: 0;
    height: 50px;
    background: #f0f0f0;
    text-align: center;
    line-height: 50px;
    font-weight: bold;
}
body {
    margin-top: 60px;
}
";

            // Append style to the document body (avoid using document.Head)
            document.Body.AppendChild(style);

            // Render the document to PDF
            using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
            {
                document.RenderTo(device);
            }

            Console.WriteLine("PDF generated successfully at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}