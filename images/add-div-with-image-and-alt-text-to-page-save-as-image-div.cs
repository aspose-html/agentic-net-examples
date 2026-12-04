// Open page.html, add a div containing an image with alt text, and save image_div.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "image_div.html";

            // Ensure the input file exists
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the existing HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the body element
            Aspose.Html.HTMLElement body = document.Body;

            // Create a new div element
            Aspose.Html.Dom.Element div = document.CreateElement("div");

            // Create a new img element
            Aspose.Html.HTMLImageElement img = (Aspose.Html.HTMLImageElement)document.CreateElement("img");
            img.Src = "image.png";
            img.Alt = "Sample Image";

            // Append the img to the div, and the div to the body
            div.AppendChild(img);
            body.AppendChild(div);

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}