// Load HTML, set inline text-align:center on all h2 elements, then save HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h2>First Heading</h2><h2>Second Heading</h2><p>Sample paragraph.</p></body></html>";
            string baseUri = "about:blank";

            // Load HTML document from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Get all <h2> elements
            Aspose.Html.Collections.HTMLCollection h2Elements = document.GetElementsByTagName("h2");

            // Apply inline style to each <h2>
            for (int i = 0; i < h2Elements.Length; i++)
            {
                Aspose.Html.HTMLElement h2 = (Aspose.Html.HTMLElement)h2Elements[i];
                h2.SetAttribute("style", "text-align:center;");
            }

            // Save modified HTML
            string outputPath = "output.html";
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}