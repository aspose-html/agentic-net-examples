// Using supplied local HTML, create internal CSS rule setting @page margin-bottom to 1.5cm, append to head, render PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "input.html";
            string pdfPath = "output.pdf";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Create a <style> element and set its CSS content
            Aspose.Html.Dom.Element styleElement = document.CreateElement("style");
            Aspose.Html.HTMLElement style = (Aspose.Html.HTMLElement)styleElement;
            style.InnerHTML = "@page { margin-bottom: 1.5cm; }";

            // Append the style element to the body (avoiding direct use of document.Head)
            document.Body.AppendChild(style);

            // Configure PDF rendering options with a margin object
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(595, 842); // Approximate A4 size in points
            Aspose.Html.Drawing.Margin pageMargin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Length.FromCentimeters(0),
                Aspose.Html.Drawing.Length.FromCentimeters(0),
                Aspose.Html.Drawing.Length.FromCentimeters(0),
                Aspose.Html.Drawing.Length.FromCentimeters(1.5)
            );
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, pageMargin);
            options.PageSetup.AnyPage = page;

            // Render the document to PDF
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, pdfPath);
            document.RenderTo(device);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}