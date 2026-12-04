// Open page.html, add a styled red square div to body, and save styled_div.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "styled_div.html";

            // Ensure the input file exists
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element
            Aspose.Html.Collections.HTMLCollection bodyCollection = document.GetElementsByTagName("body");
            if (bodyCollection.Length == 0)
            {
                throw new InvalidOperationException("The document does not contain a <body> element.");
            }
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)bodyCollection[0];

            // Create a red square <div>
            Aspose.Html.HTMLElement div = (Aspose.Html.HTMLElement)document.CreateElement("div");
            div.SetAttribute("style", "width:100px;height:100px;background-color:red;");

            // Append the div to the body
            body.AppendChild(div);

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"Styled HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}