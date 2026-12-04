// Using supplied local HTML, replace external stylesheet link with compact.css and render the document to PDF.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Rendering.Pdf;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.html";
                string outputPath = "output.pdf";

                // Create a minimal sample HTML file if it does not exist
                if (!File.Exists(inputPath))
                {
                    string sampleHtml = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><h1>Hello World</h1></body></html>";
                    File.WriteAllText(inputPath, sampleHtml);
                }

                // Load the HTML document from the local file
                HTMLDocument document = new HTMLDocument(inputPath);

                // Replace external stylesheet links with compact.css
                HTMLCollection links = document.GetElementsByTagName("link");
                for (int i = 0; i < links.Length; i++)
                {
                    HTMLElement link = links[i] as HTMLElement;
                    if (link != null)
                    {
                        string rel = link.GetAttribute("rel");
                        if (!string.IsNullOrEmpty(rel) && rel.Equals("stylesheet", StringComparison.OrdinalIgnoreCase))
                        {
                            link.SetAttribute("href", "compact.css");
                        }
                    }
                }

                // Render the modified document to PDF
                using (PdfDevice device = new PdfDevice(outputPath))
                {
                    document.RenderTo(device);
                }

                Console.WriteLine("PDF generated at " + Path.GetFullPath(outputPath));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}