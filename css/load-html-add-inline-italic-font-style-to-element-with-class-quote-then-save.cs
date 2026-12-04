// Load HTML, add inline italic font-style to element with class quote, then save.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><p class=\"quote\">Sample quote</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <p> elements
            Aspose.Html.Collections.HTMLCollection paragraphs = document.GetElementsByTagName("p");

            // Iterate and modify elements with class 'quote'
            for (int i = 0; i < paragraphs.Length; i++)
            {
                Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)paragraphs[i];
                string classAttr = element.GetAttribute("class");
                if (!string.IsNullOrEmpty(classAttr) && classAttr.Contains("quote"))
                {
                    // Add inline italic style
                    element.SetAttribute("style", "font-style: italic;");
                }
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}