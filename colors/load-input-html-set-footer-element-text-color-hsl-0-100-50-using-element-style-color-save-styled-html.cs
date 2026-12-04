// Load input.html, set footer element text color hsl(0,100%,50%) using HTMLElement.Style.Color, save styled.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "styled.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><footer>Footer text</footer></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Find the first <footer> element
            HTMLCollection footers = document.GetElementsByTagName("footer");
            if (footers.Length > 0)
            {
                // Cast to HTMLElement and set the text color using HSL
                HTMLElement footer = footers[0] as HTMLElement;
                if (footer != null)
                {
                    footer.Style.Color = "hsl(0,100%,50%)";
                }
            }

            // Save the modified document
            document.Save(outputPath);
            System.Console.WriteLine($"Styled HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}