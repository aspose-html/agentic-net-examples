// Load input.html, write CSS file theme.css containing .title { color: navy; }, add link element to head, save styled.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string inputPath = "input.html";
            string cssPath = "theme.css";
            string outputPath = "styled.html";

            // Ensure input HTML file exists
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head></head><body><h1 class=\"title\">Sample Title</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Write CSS file
            string cssContent = ".title { color: navy; }";
            File.WriteAllText(cssPath, cssContent);

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get the <head> element
            HTMLCollection headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length == 0)
            {
                throw new InvalidOperationException("The document does not contain a <head> element.");
            }
            HTMLElement head = (HTMLElement)headCollection[0];

            // Create <link> element for the stylesheet
            Element link = document.CreateElement("link");
            link.SetAttribute("rel", "stylesheet");
            link.SetAttribute("href", cssPath);

            // Append the link to the head
            head.AppendChild(link);

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Styled HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}