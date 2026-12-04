// Load source.html, retrieve 'href' attribute from element with ID 'linkHome' and write to href.txt.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "href.txt";

            // Create a minimal source.html if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><a id=\"linkHome\" href=\"https://example.com\">Home</a></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Retrieve the element with ID 'linkHome'
            var element = document.GetElementById("linkHome") as Aspose.Html.Dom.Element;
            if (element == null)
                throw new System.Exception("Element with ID 'linkHome' not found.");

            // Get the 'href' attribute value
            string hrefValue = element.GetAttribute("href");
            if (hrefValue == null)
                throw new System.Exception("'href' attribute not found on element with ID 'linkHome'.");

            // Write the href value to href.txt
            System.IO.File.WriteAllText(outputPath, hrefValue);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}