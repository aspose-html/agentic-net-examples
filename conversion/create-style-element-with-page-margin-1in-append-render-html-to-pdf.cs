// Create a style element containing @page { margin: 1in; }, append, render HTML to PDF.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.pdf";

            // Create a new empty HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();

            // Create a <style> element and set its CSS content
            Aspose.Html.HTMLElement style = (Aspose.Html.HTMLElement)document.CreateElement("style");
            style.InnerHTML = "@page { margin: 1in; }";

            // Append the style element to the document body
            document.Body.AppendChild(style);

            // Render the document to PDF
            using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
            {
                document.RenderTo(device);
            }

            Console.WriteLine("PDF generated at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}