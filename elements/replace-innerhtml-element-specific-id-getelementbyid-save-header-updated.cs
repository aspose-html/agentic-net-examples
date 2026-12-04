// Replace innerHTML of element with specific ID using GetElementById and save as header_updated.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "header.html";
            string outputPath = "header_updated.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"header\">Original Header</div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the element by ID and replace its inner HTML
            Aspose.Html.Dom.Element element = document.GetElementById("header");
            if (element != null)
            {
                Aspose.Html.HTMLElement htmlElement = (Aspose.Html.HTMLElement)element;
                htmlElement.InnerHTML = "<h1>Updated Header</h1>";
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}