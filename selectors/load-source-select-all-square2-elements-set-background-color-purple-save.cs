// Load source.html, select all .square2 elements with QuerySelectorAll(".square2"), foreach element set attribute style to "background-color:purple;", and save to setstyle_square2_purple.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "setstyle_square2_purple.html";

            // Create a minimal sample input file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div class=\"square2\">Box</div><div class=\"square2\">Another</div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all elements with class 'square2'
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".square2");

            // Set background color to purple for each selected element
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "purple";
            }

            // Save the modified document
            document.Save(outputPath);

            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}