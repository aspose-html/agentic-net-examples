// Using supplied local HTML, create a style element with -aspose- total pages function, append to head, render PDF.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input HTML file
            string inputPath = "input.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, Aspose.HTML!</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a <style> element with -aspose- total pages function
            Aspose.Html.Dom.Element style = document.CreateElement("style");
            ((Aspose.Html.HTMLElement)style).InnerHTML = "@page { @bottom-center { content: \"- \" counter(page) \" of \" counter(pages) \" -\"; } }";

            // Append the style element to <head>
            Aspose.Html.Collections.HTMLCollection heads = document.GetElementsByTagName("head");
            if (heads.Length > 0)
            {
                Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)heads[0];
                head.AppendChild(style);
            }
            else
            {
                // Fallback: append to body if <head> not found
                document.Body.AppendChild(style);
            }

            // Set up PDF rendering options
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842)); // A4 size in points
            options.BackgroundColor = Color.White;

            // Render to PDF
            string outputPath = "output.pdf";
            using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath))
            {
                document.RenderTo(device);
            }

            Console.WriteLine("PDF generated successfully at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}