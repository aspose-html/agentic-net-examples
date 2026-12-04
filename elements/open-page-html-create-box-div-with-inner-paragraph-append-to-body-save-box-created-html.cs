// Open page.html, create a box div with inner paragraph, append to body, and save box_created.html.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "box_created.html";

            // Ensure the input file exists
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the existing HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(inputPath);

            // Get the body element
            Aspose.Html.HTMLElement body = doc.Body;

            // Create a <div> element
            Aspose.Html.HTMLElement div = (Aspose.Html.HTMLElement)doc.CreateElement("div");

            // Create a <p> element with text
            Aspose.Html.HTMLParagraphElement paragraph = (Aspose.Html.HTMLParagraphElement)doc.CreateElement("p");
            Aspose.Html.Dom.Text textNode = doc.CreateTextNode("This is a paragraph inside a box.");
            paragraph.AppendChild(textNode);

            // Append the paragraph to the div
            div.AppendChild(paragraph);

            // Append the div to the body
            body.AppendChild(div);

            // Save the modified document
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}