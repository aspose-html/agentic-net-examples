// Perform incremental conversion of large HTML files to PDF by processing sections with separate PdfDevice instances.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Pdf;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "large.html";
            string outputPath = "output.pdf";

            // Create a sample large HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample Large HTML</title></head>
<body>
<div class='section'><h1>Section 1</h1><p>Content of the first section.</p></div>
<div class='section'><h1>Section 2</h1><p>Content of the second section.</p></div>
<div class='section'><h1>Section 3</h1><p>Content of the third section.</p></div>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the full document
            Aspose.Html.HTMLDocument fullDoc = new Aspose.Html.HTMLDocument(inputPath);

            // Retrieve sections by class name
            Aspose.Html.Collections.HTMLCollection sections = fullDoc.GetElementsByClassName("section");
            int count = Math.Min(3, sections.Length);
            if (count == 0)
            {
                Console.WriteLine("No sections found to process.");
                return;
            }

            // Prepare individual section documents
            Aspose.Html.HTMLDocument[] sectionDocs = new Aspose.Html.HTMLDocument[count];
            for (int i = 0; i < count; i++)
            {
                Aspose.Html.Dom.Node node = sections[i];
                Aspose.Html.HTMLElement element = node as Aspose.Html.HTMLElement;
                if (element == null)
                {
                    Console.WriteLine($"Section {i + 1} is not an HTMLElement.");
                    return;
                }

                string innerHtml = element.InnerHTML;
                string sectionHtml = $"<html><body>{innerHtml}</body></html>";
                sectionDocs[i] = new Aspose.Html.HTMLDocument(sectionHtml, "about:blank");
            }

            // Configure PDF rendering options
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842)); // A4 size in points
            options.BackgroundColor = System.Drawing.Color.White;

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            // Render sections incrementally into a single PDF
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, sectionDocs[0], count > 1 ? sectionDocs[1] : null, count > 2 ? sectionDocs[2] : null);

            Console.WriteLine($"PDF successfully created at '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}