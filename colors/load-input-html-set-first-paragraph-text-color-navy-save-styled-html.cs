// Load input.html, set first paragraph text color navy using HTMLElement.Style.Color, save styled.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "styled.html";

            // Create a minimal input file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>First paragraph.</p><p>Second paragraph.</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all paragraph elements
            Aspose.Html.Collections.HTMLCollection paragraphs = document.GetElementsByTagName("p");

            // Change the color of the first paragraph to navy
            if (paragraphs.Length > 0)
            {
                Aspose.Html.HTMLElement firstParagraph = paragraphs[0] as Aspose.Html.HTMLElement;
                if (firstParagraph != null)
                {
                    firstParagraph.Style.Color = "navy";
                }
            }

            // Save the modified document
            document.Save(outputPath);

            System.Console.WriteLine("Styled HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}