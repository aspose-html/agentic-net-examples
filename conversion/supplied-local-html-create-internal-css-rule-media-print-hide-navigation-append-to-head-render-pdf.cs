// Using supplied local HTML, create internal CSS rule for @media print that hides navigation, append to head, render PDF.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Rendering.Pdf;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = @"<!DOCTYPE html>
<html>
<head>
    <title>Sample</title>
</head>
<body>
    <nav>
        <ul>
            <li>Home</li>
            <li>About</li>
        </ul>
    </nav>
    <div>
        <p>Hello, world!</p>
    </div>
</body>
</html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <head> element
            Aspose.Html.Collections.HTMLCollection headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length == 0)
                throw new InvalidOperationException("The document does not contain a <head> element.");
            Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)headCollection[0];

            // Create a <style> element with @media print rule to hide navigation
            Aspose.Html.HTMLElement styleElement = (Aspose.Html.HTMLElement)document.CreateElement("style");
            styleElement.InnerHTML = "@media print { nav { display: none; } }";

            // Append the style element to the head
            head.AppendChild(styleElement);

            // Render the modified document to PDF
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