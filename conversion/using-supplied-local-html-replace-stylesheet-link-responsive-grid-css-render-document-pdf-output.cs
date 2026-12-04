// Using supplied local HTML, replace stylesheet link with responsive-grid.css and render the document to PDF output.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "result.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <title>Sample</title>
    <link rel=""stylesheet"" href=""original.css"">
</head>
<body>
    <h1>Hello, Aspose.HTML!</h1>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Replace stylesheet link href with responsive-grid.css
            Aspose.Html.Collections.HTMLCollection links = document.GetElementsByTagName("link");
            for (int i = 0; i < links.Length; i++)
            {
                Aspose.Html.HTMLLinkElement link = links[i] as Aspose.Html.HTMLLinkElement;
                if (link != null && link.Rel == "stylesheet")
                {
                    link.Href = "responsive-grid.css";
                }
            }

            // Render the document to PDF
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath);
            document.RenderTo(device);

            Console.WriteLine("PDF generated successfully at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}