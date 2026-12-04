// Using supplied local HTML, replace existing stylesheet link with new-layout.css and render the document to PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"old.css\"></head><body><h1>Hello World</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the local file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Replace existing stylesheet link href with new-layout.css
            Aspose.Html.Collections.HTMLCollection links = document.GetElementsByTagName("link");
            for (int i = 0; i < links.Length; i++)
            {
                Aspose.Html.HTMLElement link = (Aspose.Html.HTMLElement)links[i];
                string rel = link.GetAttribute("rel");
                if (rel != null && rel.Equals("stylesheet", System.StringComparison.OrdinalIgnoreCase))
                {
                    link.SetAttribute("href", "new-layout.css");
                }
            }

            // Render the modified document to PDF
            using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
            {
                document.RenderTo(device);
            }

            System.Console.WriteLine("PDF successfully saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}