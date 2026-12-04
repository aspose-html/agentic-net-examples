// Load page.html, set bold font-weight style on all span elements, and save spans_styled.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "spans_styled.html";

            // Create a minimal sample file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><span>First</span> <span>Second</span></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <span> elements
            Aspose.Html.Collections.HTMLCollection spans = document.GetElementsByTagName("span");

            // Apply bold font-weight style to each span
            for (int i = 0; i < spans.Length; i++)
            {
                Aspose.Html.HTMLElement span = (Aspose.Html.HTMLElement)spans[i];
                span.Style.SetProperty("font-weight", "bold");
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}