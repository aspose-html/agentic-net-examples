// Load source.html, select all div elements with QuerySelectorAll("div"), foreach element set attribute style to "background-color:teal;", and save to setstyle_div_teal.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "setstyle_div_teal.html";

            // Create a minimal sample file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<html><body><div>Sample</div><p>Paragraph</p><div>Another</div></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all div elements
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("div");

            // Set background color style for each div
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "teal";
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Modified HTML saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}