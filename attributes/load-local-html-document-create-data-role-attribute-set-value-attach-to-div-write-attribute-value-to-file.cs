// Load a local HTML document, create a new attribute with CreateAttribute('data-role'), set its value, attach it to a div, and write the attribute value to a file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "attribute.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"myDiv\">Content</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the local HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the first <div> element
            Aspose.Html.Collections.HTMLCollection divs = document.GetElementsByTagName("div");
            if (divs.Length == 0)
                throw new Exception("No <div> elements found in the document.");

            var div = (Aspose.Html.Dom.Element)divs[0];

            // Create a new attribute, set its value, and attach it to the <div>
            var attribute = document.CreateAttribute("data-role");
            attribute.Value = "example";
            div.Attributes.SetNamedItem(attribute);

            // Write the attribute value to a file
            File.WriteAllText(outputPath, attribute.Value);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}