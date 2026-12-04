// Load source.html, select all div elements with QuerySelectorAll("div"), foreach element set attribute style to "background-color:red;", and save to setstyle_div_red.html.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "setstyle_div_red.html";

            // Create a minimal source.html if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div>First</div><div>Second</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all div elements
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("div");

            // Set background color to red for each div
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "red";
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Processing completed. Output saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}