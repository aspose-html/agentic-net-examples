// Using supplied local HTML, replace existing stylesheet link with alternate.css and render the document to PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><p>Hello World</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Replace existing stylesheet link href with alternate.css
            var links = document.GetElementsByTagName("link");
            for (int i = 0; i < links.Length; i++)
            {
                var link = links[i] as Aspose.Html.HTMLElement;
                if (link != null)
                {
                    string rel = link.GetAttribute("rel");
                    if (!string.IsNullOrEmpty(rel) && rel.Equals("stylesheet", StringComparison.OrdinalIgnoreCase))
                    {
                        link.SetAttribute("href", "alternate.css");
                    }
                }
            }

            // Render the modified document to PDF
            using (var device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
            {
                document.RenderTo(device);
            }

            Console.WriteLine("PDF generated at: " + System.IO.Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}