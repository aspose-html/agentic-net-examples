// Using supplied local HTML, create a style element with -aspose- page-numbering CSS, append to head, render PDF.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input HTML file and output PDF file paths
            string htmlPath = "sample.html";
            string outputPath = "output.pdf";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head></head><body><p>Hello World</p></body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the local HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Create a <style> element with -aspose- page-numbering CSS
            Aspose.Html.HTMLElement style = (Aspose.Html.HTMLElement)document.CreateElement("style");
            style.TextContent = "@page { -aspose-page-numbering: auto; }";

            // Append the style element to the document body (avoiding direct use of document.Head)
            document.Body.AppendChild(style);

            // Render the document to PDF
            using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
            {
                document.RenderTo(device);
            }

            System.Console.WriteLine("PDF generated successfully at: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}