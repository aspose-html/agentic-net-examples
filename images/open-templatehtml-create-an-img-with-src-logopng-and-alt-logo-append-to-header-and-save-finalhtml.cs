// Open template.html, create an img with src 'logo.png' and alt 'Logo', append to header, and save final.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "template.html";
            string outputPath = "final.html";

            // Ensure the template file exists
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><header></header></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document from the template file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the first <header> element
            var headers = document.GetElementsByTagName("header");
            if (headers.Length == 0)
                throw new Exception("No <header> element found in the template.");

            var header = (Aspose.Html.HTMLElement)headers[0];

            // Create an <img> element
            Aspose.Html.Dom.Element img = document.CreateElement("img");
            img.SetAttribute("src", "logo.png");
            img.SetAttribute("alt", "Logo");

            // Append the <img> to the <header>
            header.AppendChild(img);

            // Save the modified document
            var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save(outputPath, saveOptions);

            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}