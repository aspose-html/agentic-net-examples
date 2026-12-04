// Load input.html, replace existing stylesheet link href with newstyles.css defining body color #222222, save styled.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;

public class Program
{
    public static void Main()
    {
        try
        {
            // File paths
            string inputPath = "input.html";
            string cssPath = "newstyles.css";
            string outputPath = "styled.html";

            // Create a minimal input HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"oldstyles.css\"></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Create the new stylesheet file
            string cssContent = "body { color: #222222; }";
            File.WriteAllText(cssPath, cssContent);

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Find the first <link rel=\"stylesheet\"> element and replace its href
            Node node = document.QuerySelector("link[rel='stylesheet']");
            if (node != null && node is Element element)
            {
                element.SetAttribute("href", cssPath);
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine("Styled document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}