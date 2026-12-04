// Load an HTML file, change the first div's text color to #A52A2A via inline CSS, and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><div>Sample Text</div></body></html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the first <div> element and change its text color
            var divs = document.GetElementsByTagName("div");
            if (divs.Length > 0)
            {
                var firstDiv = (Aspose.Html.HTMLElement)divs[0];
                firstDiv.Style.Color = "#A52A2A";
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine("Modified HTML saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}