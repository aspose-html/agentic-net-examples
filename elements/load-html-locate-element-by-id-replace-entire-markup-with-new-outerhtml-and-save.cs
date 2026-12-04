// Load HTML, locate element by ID, replace its entire markup by assigning new OuterHTML string, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"target\">Original</div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Locate the element by its ID
            Aspose.Html.Dom.Element element = document.GetElementById("target");
            if (element != null)
            {
                // Replace the entire markup of the element
                element.OuterHTML = "<section id=\"target\"><h1>Replaced Content</h1></section>";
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