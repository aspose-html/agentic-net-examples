// Load an HTML file, change the first list item's text color to #4682B4 using inline CSS, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><ul><li>Item 1</li><li>Item 2</li></ul></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the first <li> element and change its text color using inline CSS
            Aspose.Html.HTMLElement firstListItem = (Aspose.Html.HTMLElement)document.GetElementsByTagName("li")[0];
            firstListItem.Style.Color = "#4682B4";

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Modified HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}