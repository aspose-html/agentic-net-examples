// Load source.html, select all .square2 elements with QuerySelectorAll(".square2"), foreach element set attribute style to "background-color:brown;", and save to setstyle_square2_brown.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "setstyle_square2_brown.html";

            // Create a minimal sample input file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><head><title>Sample</title></head><body>" +
                                    "<div class='square2'>Box 1</div>" +
                                    "<div class='square2'>Box 2</div>" +
                                    "<div class='other'>No change</div>" +
                                    "</body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all elements with class 'square2'
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".square2");

            // Set the background color to brown for each selected element
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "brown";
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