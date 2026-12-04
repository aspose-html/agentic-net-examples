// Open page.html, add a promo div with special offer paragraph to body, and save promo_div.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "promo_div.html";

            // Create a minimal input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Welcome</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the existing HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a new <div> element for the promo
            var promoDiv = document.CreateElement("div");
            promoDiv.SetAttribute("class", "promo");

            // Create a <p> element with the special offer text
            var paragraph = document.CreateElement("p");
            var textNode = document.CreateTextNode("Special offer: Get 20% off on all items!");
            paragraph.AppendChild(textNode);

            // Assemble the promo div
            promoDiv.AppendChild(paragraph);
            document.Body.AppendChild(promoDiv);

            // Save the modified document
            var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save(outputPath, saveOptions);

            Console.WriteLine($"Modified HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}