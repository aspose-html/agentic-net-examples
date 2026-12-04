// Using supplied local HTML, replace external stylesheet link with minimal.css and render the document to PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string cssPath = "minimal.css";
            string outputPath = "output.pdf";

            if (!System.IO.File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><p>Hello World</p></body></html>";
                System.IO.File.WriteAllText(inputPath, htmlContent);
            }

            if (!System.IO.File.Exists(cssPath))
            {
                string cssContent = "p { color: red; }";
                System.IO.File.WriteAllText(cssPath, cssContent);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var links = document.GetElementsByTagName("link");
            for (int i = 0; i < links.Length; i++)
            {
                var link = links[i] as Aspose.Html.HTMLLinkElement;
                if (link != null && link.GetAttribute("rel") == "stylesheet")
                {
                    link.SetAttribute("href", "minimal.css");
                }
            }

            using (var device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
            {
                var renderer = new Aspose.Html.Rendering.HtmlRenderer();
                renderer.Render(device, document);
            }

            System.Console.WriteLine("PDF generated at: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}