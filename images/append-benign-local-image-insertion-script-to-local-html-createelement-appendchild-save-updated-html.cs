// In supplied local HTML, append a supplied benign local image-insertion script to the document using CreateElement("script") and AppendChild and save the updated HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document from the local file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element
            Aspose.Html.Collections.HTMLCollection bodyCollection = document.GetElementsByTagName("body");
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)bodyCollection[0];

            // Create a <script> element
            Aspose.Html.HTMLElement script = (Aspose.Html.HTMLElement)document.CreateElement("script");
            script.SetAttribute("type", "text/javascript");
            script.InnerHTML = "var img=document.createElement('img'); img.src='image.png'; document.body.appendChild(img);";

            // Append the script to the body
            body.AppendChild(script);

            // Save the updated HTML document
            Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save(outputPath, saveOptions);

            Console.WriteLine("HTML document updated and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}