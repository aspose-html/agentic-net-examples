// Create a CSS rule using -aspose- page‑margin to add printable margins around canvas content.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.pdf";

            // Create an empty HTML document
            var document = new Aspose.Html.HTMLDocument();

            // Create a style element and add CSS rule for printable margins
            var style = (Aspose.Html.HTMLElement)document.CreateElement("style");
            style.InnerHTML = "canvas { -aspose-page-margin: 1in; }";

            // Append the style to the document body
            document.Body.AppendChild(style);

            // Create a canvas element
            var canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)500;
            canvas.Height = (ulong)300;

            // Append the canvas to the document body
            document.Body.AppendChild(canvas);

            // Render the document (including the canvas) to PDF
            using (var device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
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