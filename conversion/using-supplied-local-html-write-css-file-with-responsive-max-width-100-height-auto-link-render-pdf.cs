// Using supplied local HTML, write CSS file with .responsive { max-width: 100%; height: auto; }, link, render PDF.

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

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><img src=\"image.jpg\" class=\"responsive\"/></body></html>";
                File.WriteAllText(htmlPath, htmlContent);
            }

            // Write the CSS file
            string cssContent = ".responsive { max-width: 100%; height: auto; }";
            File.WriteAllText(cssPath, cssContent);

            // Load the HTML document with a base URI so the CSS link resolves
            string baseUri = new Uri(baseDir + Path.DirectorySeparatorChar).AbsoluteUri;
            var document = new Aspose.Html.HTMLDocument(htmlPath, baseUri);

            // Create a <link> element for the stylesheet and append it to <head>
            var link = (Aspose.Html.HTMLElement)document.CreateElement("link");
            link.SetAttribute("rel", "stylesheet");
            link.SetAttribute("href", "style.css");
            var head = (Aspose.Html.HTMLElement)document.GetElementsByTagName("head")[0];
            head.AppendChild(link);

            // Render the document to PDF
            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfPath);
            document.RenderTo(device);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}