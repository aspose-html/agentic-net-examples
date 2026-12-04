// Load HTML, add inline bold font-weight to all strong elements, then save HTML.

using System;

class Program
{
    static void Main()
    {
        string inputPath = "input.html";
        string outputPath = "output.html";

        // Create a minimal sample HTML file if it does not exist
        if (!System.IO.File.Exists(inputPath))
        {
            string sampleHtml = "<html><body><p>This is a <strong>test</strong> paragraph.</p></body></html>";
            System.IO.File.WriteAllText(inputPath, sampleHtml);
        }

        try
        {
            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <strong> elements
            var strongElements = document.GetElementsByTagName("strong");

            // Apply inline bold font-weight to each <strong> element
            for (int i = 0; i < strongElements.Length; i++)
            {
                Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)strongElements[i];
                element.Style.FontWeight = "bold";
            }

            // Save the modified HTML document
            document.Save(outputPath);
            System.Console.WriteLine("Modified HTML saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}